using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using HRDictionaryAPI.DTOs;

namespace HRDictionaryAPI.Services
{
    public interface IResourceResponseService
    {
        Task<bool> SubmitResponsesAsync(ResourceResponseSubmissionDto submission);
        Task<bool> UpdateResponsesAsync(ResourceResponseSubmissionDto submission);
        Task<bool> DeleteResponseByIdAsync(Guid responseId);
        Task<ResourceResponseViewDto?> GetResponseAsync(Guid questionnaireId, Guid questionId, Guid resourceId, Guid respondedBy);

    }

    public class ResourceResponseService : IResourceResponseService
    {
        private readonly IConfiguration _config;
        private readonly string _connectionString;

        public ResourceResponseService(IConfiguration config)
        {
            _config = config ?? throw new ArgumentNullException(nameof(config));
            _connectionString = _config.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
        }

        public async Task<bool> SubmitResponsesAsync(ResourceResponseSubmissionDto submission)
        {
            if (submission == null)
                throw new ArgumentNullException(nameof(submission));

            using var conn = new SqlConnection(_connectionString);
            Console.WriteLine("🔌 Connecting to DB: " + _connectionString);
            await conn.OpenAsync();
            using var tran = await conn.BeginTransactionAsync();

            try
            {
                foreach (var response in submission.Responses)
                {
                    var responseId = Guid.NewGuid();

                    var insertResponseCmd = new SqlCommand(@"
                INSERT INTO ResourceQuestionResponse 
                    (Id, ResourceId, QuestionnaireId, QuestionId, AnswerText, RespondedBy, RespondedAt)
                VALUES 
                    (@Id, @ResourceId, @QuestionnaireId, @QuestionId, @AnswerText, @RespondedBy, GETUTCDATE())
            ", conn, (SqlTransaction)tran);

                    insertResponseCmd.Parameters.AddWithValue("@Id", responseId);
                    insertResponseCmd.Parameters.AddWithValue("@ResourceId", submission.ResourceId);
                    insertResponseCmd.Parameters.AddWithValue("@QuestionnaireId", submission.QuestionnaireId);
                    insertResponseCmd.Parameters.AddWithValue("@QuestionId", response.QuestionId);
                    insertResponseCmd.Parameters.AddWithValue("@AnswerText", (object?)response.AnswerText ?? DBNull.Value);
                    insertResponseCmd.Parameters.AddWithValue("@RespondedBy", submission.RespondedBy);

                    Console.WriteLine("\n📝 SQL for ResourceQuestionResponse:");
                    foreach (SqlParameter p in insertResponseCmd.Parameters)
                    {
                        Console.WriteLine($"  ↪ {p.ParameterName}: {p.Value}");
                    }

                    await insertResponseCmd.ExecuteNonQueryAsync();

                    // ✅ Only insert options if type is "Checkbox"
                    if (response.SelectedOptionIds != null && response.SelectedOptionIds.Count > 0)
                    {
                        // ✅ Query question type
                        var typeCmd = new SqlCommand("SELECT [Type] FROM Question WHERE QuestionId = @QId", conn, (SqlTransaction)tran);
                        typeCmd.Parameters.AddWithValue("@QId", response.QuestionId);

                        var questionType = (string?)await typeCmd.ExecuteScalarAsync();

                        if (string.Equals(questionType, "Checkbox", StringComparison.OrdinalIgnoreCase))
                        {
                            foreach (var optionId in response.SelectedOptionIds)
                            {
                                var optionResponseId = Guid.NewGuid(); // 👈 Generate new ID

                                var insertOptionCmd = new SqlCommand(@"
        INSERT INTO ResourceQuestionOptionResponse
            (Id, ResourceQuestionResponseId, OptionId)
        VALUES
            (@Id, @ResponseId, @OptionId)
    ", conn, (SqlTransaction)tran);

                                insertOptionCmd.Parameters.AddWithValue("@Id", optionResponseId);
                                insertOptionCmd.Parameters.AddWithValue("@ResponseId", responseId);
                                insertOptionCmd.Parameters.AddWithValue("@OptionId", optionId);

                                Console.WriteLine("\n📝 SQL for ResourceQuestionOptionResponse:");
                                Console.WriteLine(insertOptionCmd.CommandText);
                                foreach (SqlParameter p in insertOptionCmd.Parameters)
                                {
                                    Console.WriteLine($"  ↪ {p.ParameterName}: {p.Value}");
                                }

                                await insertOptionCmd.ExecuteNonQueryAsync();
                            }

                        }
                        else
                        {
                            Console.WriteLine($"⚠️ Skipped inserting options for QuestionId {response.QuestionId} since type is '{questionType}'");
                        }
                    }
                }

                await tran.CommitAsync();
                Console.WriteLine("✅ Transaction committed successfully.");
                return true;
            }
            catch (Exception ex)
            {
                await tran.RollbackAsync();
                Console.WriteLine("❌ Transaction rolled back.");
                Console.WriteLine("💥 ERROR: " + ex.Message);
                Console.WriteLine("↪ Inner: " + ex.InnerException?.Message);
                throw new Exception("❌ Failed to submit responses", ex);
            }
        }

        public async Task<bool> UpdateResponsesAsync(ResourceResponseSubmissionDto submission)
        {
            if (submission == null)
                throw new ArgumentNullException(nameof(submission));

            using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync();
            using var tran = await conn.BeginTransactionAsync();

            try
            {
                foreach (var response in submission.Responses)
                {
                    // Step 1: Update AnswerText in ResourceQuestionResponse
                    var updateCmd = new SqlCommand(@"
                UPDATE ResourceQuestionResponse
                SET AnswerText = @AnswerText,
                    RespondedAt = GETUTCDATE()
                WHERE Id = @ResponseId
            ", conn, (SqlTransaction)tran);

                    updateCmd.Parameters.AddWithValue("@ResponseId", response.ResponseId);
                    updateCmd.Parameters.AddWithValue("@AnswerText", (object?)response.AnswerText ?? DBNull.Value);
                    await updateCmd.ExecuteNonQueryAsync();

                    // Step 2: Determine question type
                    var typeCmd = new SqlCommand(@"
                SELECT [Type] FROM Question WHERE QuestionId = @QuestionId
            ", conn, (SqlTransaction)tran);
                    typeCmd.Parameters.AddWithValue("@QuestionId", response.QuestionId);
                    var questionType = (string?)await typeCmd.ExecuteScalarAsync();

                    // Step 3: If Checkbox, update options
                    if (string.Equals(questionType, "Checkbox", StringComparison.OrdinalIgnoreCase))
                    {
                        // 3.1: Delete existing options
                        var deleteOptionsCmd = new SqlCommand(@"
                    DELETE FROM ResourceQuestionOptionResponse
                    WHERE ResourceQuestionResponseId = @ResponseId
                ", conn, (SqlTransaction)tran);
                        deleteOptionsCmd.Parameters.AddWithValue("@ResponseId", response.ResponseId);
                        await deleteOptionsCmd.ExecuteNonQueryAsync();

                        // 3.2: Re-insert new options
                        if (response.SelectedOptionIds != null)
                        {
                            foreach (var optionId in response.SelectedOptionIds)
                            {
                                var insertOptionCmd = new SqlCommand(@"
                            INSERT INTO ResourceQuestionOptionResponse (Id, ResourceQuestionResponseId, OptionId)
                            VALUES (@Id, @ResponseId, @OptionId)
                        ", conn, (SqlTransaction)tran);

                                insertOptionCmd.Parameters.AddWithValue("@Id", Guid.NewGuid());
                                insertOptionCmd.Parameters.AddWithValue("@ResponseId", response.ResponseId);
                                insertOptionCmd.Parameters.AddWithValue("@OptionId", optionId);
                                await insertOptionCmd.ExecuteNonQueryAsync();
                            }
                        }
                    }
                }

                await tran.CommitAsync();
                Console.WriteLine("✅ Individual responses updated successfully.");
                return true;
            }
            catch (Exception ex)
            {
                await tran.RollbackAsync();
                Console.WriteLine("❌ Failed to update individual responses: " + ex.Message);
                throw new Exception("❌ Update failed", ex);
            }
        }


        public async Task<bool> DeleteResponseByIdAsync(Guid responseId)
        {
            using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync();
            using var tran = await conn.BeginTransactionAsync();

            try
            {
                // Step 1: Delete from ResourceQuestionOptionResponse
                var deleteOptionsCmd = new SqlCommand(@"
            DELETE FROM ResourceQuestionOptionResponse
            WHERE ResourceQuestionResponseId = @ResponseId
        ", conn, (SqlTransaction)tran);
                deleteOptionsCmd.Parameters.AddWithValue("@ResponseId", responseId);
                await deleteOptionsCmd.ExecuteNonQueryAsync();

                // Step 2: Delete from ResourceQuestionResponse
                var deleteResponseCmd = new SqlCommand(@"
            DELETE FROM ResourceQuestionResponse
            WHERE Id = @ResponseId
        ", conn, (SqlTransaction)tran);
                deleteResponseCmd.Parameters.AddWithValue("@ResponseId", responseId);
                await deleteResponseCmd.ExecuteNonQueryAsync();

                await tran.CommitAsync();
                Console.WriteLine($"✅ Deleted response with Id: {responseId}");
                return true;
            }
            catch (Exception ex)
            {
                await tran.RollbackAsync();
                Console.WriteLine("❌ Failed to delete response: " + ex.Message);
                throw new Exception("❌ Delete failed", ex);
            }
        }

        public async Task<ResourceResponseViewDto?> GetResponseAsync(Guid questionnaireId, Guid questionId, Guid resourceId, Guid respondedBy)
        {
            using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync();

            // Step 1: Get main response row
            var cmd = new SqlCommand(@"
        SELECT Id, AnswerText
        FROM ResourceQuestionResponse
        WHERE QuestionnaireId = @QuestionnaireId
          AND QuestionId = @QuestionId
          AND ResourceId = @ResourceId
          AND RespondedBy = @RespondedBy
    ", conn);

            cmd.Parameters.AddWithValue("@QuestionnaireId", questionnaireId);
            cmd.Parameters.AddWithValue("@QuestionId", questionId);
            cmd.Parameters.AddWithValue("@ResourceId", resourceId);
            cmd.Parameters.AddWithValue("@RespondedBy", respondedBy);

            Guid? responseId = null;
            string? answerText = null;

            using var reader = await cmd.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                responseId = reader.GetGuid(0);
                answerText = reader.IsDBNull(1) ? null : reader.GetString(1);
            }

            if (responseId == null)
                return null;

            // Step 2: Get selected options (if any)
            var optionCmd = new SqlCommand(@"
        SELECT OptionId
        FROM ResourceQuestionOptionResponse
        WHERE ResourceQuestionResponseId = @ResponseId
    ", conn);
            optionCmd.Parameters.AddWithValue("@ResponseId", responseId.Value);

            var selectedOptions = new List<Guid>();
            using var optionReader = await optionCmd.ExecuteReaderAsync();
            while (await optionReader.ReadAsync())
            {
                selectedOptions.Add(optionReader.GetGuid(0));
            }

            return new ResourceResponseViewDto
            {
                ResponseId = responseId.Value,
                QuestionId = questionId,
                AnswerText = answerText,
                SelectedOptionIds = selectedOptions
            };
        }

    }
}

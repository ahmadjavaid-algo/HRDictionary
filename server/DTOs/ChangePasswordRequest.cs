public class ChangePasswordRequest
{
    public string OldPassword { get; set; } // Only required for self
    public string NewPassword { get; set; }
}

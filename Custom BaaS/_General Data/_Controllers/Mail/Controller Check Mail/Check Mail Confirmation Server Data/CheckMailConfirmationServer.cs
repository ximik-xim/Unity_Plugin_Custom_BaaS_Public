using System.Threading.Tasks;
using UnityEngine;

public class CheckMailConfirmationServer
{
    public CheckMailConfirmationServer(Task taskCallback, bool isEmailVerified)
    {
        _taskCallback = taskCallback;
        _isEmailVerified = isEmailVerified;
    }
        
    public Task TaskCallback => _taskCallback;
    private Task _taskCallback;

    public bool IsEmailVerified => _isEmailVerified;
    private bool _isEmailVerified;
}

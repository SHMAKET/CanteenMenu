using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Data.Models;

public abstract class BaseModel
{

    protected virtual bool SetProperty<T>(ref T member, T value, [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(member, value))
            return false;
        member = value;
        return true;
    }
}
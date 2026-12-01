using UnityEngine;
using UnityEngine.Events;

public abstract class BaseEventChannelSO : ScriptableObject
{
    [Tooltip("The action to perform when the event is raised.")]
    public UnityAction OnEventRaised;
    public virtual void RaiseEvent()
    {
        Debug.Log("RaiseEvent "+name);
        OnEventRaised?.Invoke();
    }
}

public abstract class BaseEventChannelSO<T> : BaseEventChannelSO
{
    [Tooltip("The action to perform when the event is raised.")]
    public new UnityAction<T> OnEventRaised;

    public override void RaiseEvent()
    {
        Debug.LogWarning("This RaiseEvent method requires a parameter. Use RaiseEvent(T value) instead.");
    }
    public void RaiseEvent(T value)
    {
        OnEventRaised?.Invoke(value);
    }
}

public abstract class BaseEventChannelSO<T, U> : BaseEventChannelSO
{
    [Tooltip("The action to perform when the event is raised.")]
    public new UnityAction<T, U> OnEventRaised;

    public override void RaiseEvent()
    {
        Debug.LogWarning("This RaiseEvent method requires two parameters. Use RaiseEvent(T value, U value2) instead.");
    }

    public void RaiseEvent(T value, U value2)
    {
        OnEventRaised?.Invoke(value, value2);
    }
}
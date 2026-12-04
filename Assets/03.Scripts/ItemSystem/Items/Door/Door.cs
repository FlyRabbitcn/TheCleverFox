using FlyRabbit.EventBus;
using UnityEngine;

public class Door : Item
{
    /// <summary>本次接触是否已经发送过事件，避免玩家站在门上时每个物理帧重复发送</summary>
    private bool m_HasTriggered;

    private void OnTriggerStay2D(Collider2D collision)
    {
        //如果我已经被冻结则不做响应
        if (IsFrozen)
        {
            return;
        }
        //如果碰撞的物体不在我的中心位置附近则不作响应
        if (Mathf.Abs(collision.transform.position.x - transform.position.x) > 0.05)
        {
            return;
        }
        //如果碰撞的物体不是Fox则不做响应
        if (collision.gameObject.GetComponent<Fox>() == null)
        {
            return;
        }
        //本次接触已经触发过则不做响应
        if (m_HasTriggered)
        {
            return;
        }

        m_HasTriggered = true;
        //发送事件
        EventBus.TriggerEvent(EventMessage.Gameplay.OnPlayerTryOpenDoor.Instance);
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        //玩家离开后重置，允许下次接触再次触发
        if (collision.gameObject.GetComponent<Fox>() == null)
        {
            return;
        }

        m_HasTriggered = false;
    }

    public override void OnPoolRelease()
    {
        m_HasTriggered = false;
    }
}

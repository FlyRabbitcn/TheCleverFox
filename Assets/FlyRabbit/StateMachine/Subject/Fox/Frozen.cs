using UnityEngine;

namespace FlyRabbit.StateMachine.FoxState
{
    public class Frozen : FoxStateBase
    {

        public override void OnEnter()
        {
            //进入冻结状态时，冻结动画，禁用重力，归零速度
            StateMachine.Owner.AnimationSpeed = 0;
            StateMachine.Owner.Rigidbody2D.gravityScale = 0;
            StateMachine.Owner.Rigidbody2D.velocity = Vector2.zero;
        }
        public override void OnExit()
        {
            //离开时复原
            StateMachine.Owner.AnimationSpeed = 1;
            StateMachine.Owner.Rigidbody2D.gravityScale = 1;
        }


        public Frozen(StateMachine<Fox> stateMachine) : base(stateMachine) { }
    }
}
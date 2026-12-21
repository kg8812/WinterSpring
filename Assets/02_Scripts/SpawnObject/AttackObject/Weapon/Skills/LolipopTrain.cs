using UnityEngine;
using Apis.Utilities;

namespace Apis.SpawnObjects.AttackObjects
{
    public class LolipopTrain : Projectile
    {

        public override void Fire(bool rotateWithPlayerX = true)
        {
            base.Fire(rotateWithPlayerX);
            Direction = rigid.linearVelocity.x > 0 ? EActorDirection.Right : EActorDirection.Left;
        }

        private void OnCollisionEnter2D(Collision2D other)
        {
            if (other.gameObject.layer == Layers.Wall)
            {
                rigid.linearVelocity = new Vector2(Mathf.Abs(firstVelocity.x) * -(int)Direction, rigid.linearVelocity.y);
                Direction = rigid.linearVelocity.x > 0 ? EActorDirection.Right : EActorDirection.Left;
            }
        }
    }
}
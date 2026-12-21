using System;
using System.Collections;
using UnityEngine;
using Apis.Actors.Players;
using Apis.Items;
using Apis.Utilities.Managers;

namespace Apis.Stages.ItemDrops
{
    public class Germ: DropItem
    {
        public int germId;
        [SerializeField] private float germForce = 3f;
        [SerializeField] private float radius = 120f;
        [SerializeField] private Collider2D col;
        [SerializeField] private float followPower = 2f;
        
        public int Amount { get; set; }
        
        private const float germJoopDelay = 1f;
        
        private readonly WaitForSeconds _germJoopDelayWait = new WaitForSeconds(germJoopDelay);
        private AudioSource _audioSource;
        private Player player => GameManager.instance.Player;
        private bool _canJoop;

        protected void Awake()
        {
            _audioSource = GetComponent<AudioSource>();
        }

        public override void InvokeInteraction()
        {
            isInteractable = false;
            _audioSource.Play();
            ReturnObject(GameManager.Scene.CurSceneData);
        }

        public override void Dropping()
        {
            Init();
            isInteractable = true;
            float dAngle = UnityEngine.Random.Range(-radius / 2, radius / 2);
            rigid.linearVelocity = (Quaternion.Euler(0f, 0f, dAngle) * Vector2.up) * germForce;
            _canJoop = false;
            if (!ReferenceEquals(player, null))
            {
                StartCoroutine(JoopDelay());
            }
            else
            {
                InvokeInteraction();
            }
        }

        private void FixedUpdate()
        {
            Vector2 followVec = player.Position - transform.position;
            Vector2 curVec = rigid.linearVelocity;
            Vector2 toVec =
                Vector2.Lerp(curVec.normalized, followVec.normalized, followPower * Time.fixedDeltaTime).normalized *
                curVec.magnitude;

            rigid.linearVelocity = toVec;
        }
        
        private IEnumerator JoopDelay()
        {
            yield return _germJoopDelayWait;
            _canJoop = true;
            col.enabled = true;
        }
        
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (_canJoop && isInteractable && other.gameObject.CompareTag("Player"))
            {
                _canJoop = false;
                rigid.linearVelocity = Vector2.zero;
                InvokeInteraction();
            }
        }
        
        protected override void ReturnObject(SceneData _)
        {
            GameManager.Item.Germ.Return(this);
        }
    }
}
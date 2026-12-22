using UnityEngine;
using Apis.Cameras;
using Apis.Utilities.Managers;

namespace Apis.Stages.Components
{
    
    public class TA_ConfinerToggle: ITriggerActivate
    {
        private Trigger _triggerComponent;
        private PolygonCollider2D _polygon;
        private BoxCollider2D _boxCollider;

        private bool isPoly;
        private int priority;
        private bool isOn;
        private bool resetConfiner;
        
        public TA_ConfinerToggle(Trigger triggerComponent, PolygonCollider2D polygon, int priority, bool isOn)
        {
            _triggerComponent = triggerComponent;
            _polygon = polygon;
            isPoly = true;
            this.priority = priority;
            this.isOn = isOn;
        }
        
        public TA_ConfinerToggle(Trigger triggerComponent, BoxCollider2D box, int priority, bool isOn)
        {
            _triggerComponent = triggerComponent;
            _boxCollider = box;
            isPoly = false;
            this.priority = priority;
            this.isOn = isOn;
        }
        
        void SetConfiner()
        {
            // 플레이 종료 때 플레이어 충돌체가 지워지면서 "나감" 트리거가 불리는데, 관리자가 먼저 지워져 있을 수 있음
            ConfinerManager confinerManager = ConfinerManager.instance;
            CameraManager cameraManager = CameraManager.instance;
            if (confinerManager == null || cameraManager == null) return;

            if (isOn)
            {
                if (isPoly)
                {
                    confinerManager.RegisterConfiner(_polygon, priority);
                }
                else
                {
                    confinerManager.RegisterConfiner(_boxCollider, priority);
                }
            }
            else
            {
                if (isPoly)
                {
                    confinerManager.RemoveConfiner(_polygon);
                }
                else
                {
                    confinerManager.RemoveConfiner(_boxCollider);
                }
            }
            cameraManager.ConfinerForceUpdate();
            if (GameManager.SectorMag.IsFirstSector)
            {
                GameManager.SectorMag.IsFirstSector = false;
            }
        }
        public void Activate()
        {
            SetConfiner();
        }
    }
}
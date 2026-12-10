using chamwhy.UI.Focus;
using Save.Schema;

namespace chamwhy
{
    public class UISetting_Content: UI_FocusContent
    {
        public FocusParent focusParent;

        public override void Init()
        {
            base.Init();
            focusParent ??= GetComponent<FocusParent>();
            focusParent?.InitCheck();
        }

        public virtual void ResetBySaveData()
        {
            
        }

        public override void Control()
        {
            focusParent?.Control();
        }

        public override void OnOpen()
        {
            focusParent?.FocusReset();
        }
    }
}
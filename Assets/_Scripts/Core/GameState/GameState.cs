namespace _Scripts.Core.GameState
{
    public abstract class GameState
    {
        protected GameStateManager stateManager;
        
        public GameState(GameStateManager stateManager)
        {
            this.stateManager = stateManager;
        }
        
        public virtual void Enter()
        {
            
        }
        
        public virtual void Update()
        {

        }
        
        public virtual void FixedUpdate()
        {
            
        }
        
        public virtual void Exit()
        {
            
        }
    }
}
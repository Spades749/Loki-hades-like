using UnityEngine;

namespace _Scripts.Player.Controllers
{
    public struct PlayerInputData
    {
        public Vector2 moveInput;
        
        public bool jumpPressed;
        public bool jumpHeld;
        public bool normalAttackPressed;
        public bool specialAttackPressed;
        public bool interactPressed;
        public bool pausePressed;
        
        public Vector2 aimInput;
        public Vector3 aimWorldPosition;
        public Vector3 aimDirection;
        
        public void ResetOneTimeInputs()
        {
            jumpPressed = false;
            normalAttackPressed = false;
            specialAttackPressed = false;
            interactPressed = false;
            pausePressed = false;
        }
        
        public bool IsMoving()
        {
            return moveInput.sqrMagnitude > 0.01f;
        }
        
        public Vector2 GetNormalizedMoveDirection()
        {
            return moveInput.normalized;
        }
    }
}
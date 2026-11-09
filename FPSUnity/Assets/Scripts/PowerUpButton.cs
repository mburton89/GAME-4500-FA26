using UnityEngine;
using UnityEngine.UI;

public class PowerUpButton : MonoBehaviour
{
    public enum PowerUpType
    {
        SpeedBoost,
        JumpBoost,
        Invincibility
    }

    public PowerUpType assignedPowerup;
    public float duration;
    public FPSController player;

    public void ActivatePowerUp()
    {
        switch(assignedPowerup)
        {
            case PowerUpType.SpeedBoost:
                player.ActivateSpeedBoost(duration);
                break;

            case PowerUpType.JumpBoost:
                //player.ActivateJumpBoost(duration);
                break;

            case PowerUpType.Invincibility:
                //player.ActivateInvincibility(duration);
                break;
        }

        GetComponent<Button>().interactable = false;

        GameManager.instance.ResumeGame();
    }
}

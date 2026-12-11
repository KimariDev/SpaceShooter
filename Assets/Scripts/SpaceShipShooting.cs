using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class SpaceShipShooting : MonoBehaviour
{
    [Header("Prefabs")]
    [SerializeField] GameObject bullet;

    [Header("Input actions")]
    [SerializeField] InputActionReference shoot;
    [SerializeField] InputActionReference bomb;

    [Header("Firing Variables")]
    [SerializeField] FiringMode[] firingModes = new FiringMode[3];
    [SerializeField, Range(0, 2)] int firingMode;
    [SerializeField] float bulletDestroyTimer;

    float lineTimer = 0;
    float circleTimer = 0;
    float arrowTimer = 0;

    [System.Serializable]
    public class FiringMode
    {
        [Range(0, 2)] public int firingModeId;
        public FiringGroup[] firingGroups;
    }

    [System.Serializable]
    public class FiringGroup
    {
        public PlayerBulletSpriteChanger.BulletType bulletType;
        public float cooldown;
        public Transform[] firingPositions;
    }

    private void OnEnable()
    {
        shoot.action.Enable();
        bomb.action.Enable();

        shoot.action.started += OnShoot;
        bomb.action.started += OnBomb;

        shoot.action.canceled += OnStopShoot;

        lineTimer = 0;
        circleTimer = 0;
        arrowTimer = 0;
    }
    private void OnDisable()
    {
        shoot.action.Disable();
        bomb.action.Disable();

        shoot.action.started -= OnShoot;
        bomb.action.started -= OnBomb;

        shoot.action.canceled -= OnStopShoot;
    }

    // Update is called once per frame
    void Update()
    {
        if (lineTimer > 0)
        {
            lineTimer -= Time.deltaTime;
        }
        if (circleTimer > 0)
        {
            circleTimer -= Time.deltaTime;
        }
        if (arrowTimer > 0)
        {
            arrowTimer -= Time.deltaTime;
        }
        if (mustshot)
        {
            for (int i = 0; i < firingModes[firingMode].firingGroups.Length; i++)
            {
                switch (firingModes[firingMode].firingGroups[i].bulletType)
                {
                    case PlayerBulletSpriteChanger.BulletType.Circle:
                        if (circleTimer <= 0)
                        {
                            for (int j = 0; j < firingModes[firingMode].firingGroups[i].firingPositions.Length; j++)
                            {
                                InstantiateBullet(bullet, firingModes[firingMode].firingGroups[i].firingPositions[j], firingModes[firingMode].firingGroups[i].bulletType);
                            }
                            circleTimer = firingModes[firingMode].firingGroups[i].cooldown;
                        }
                        break;
                    case PlayerBulletSpriteChanger.BulletType.Line:
                        if (lineTimer <= 0)
                        {
                            for (int j = 0; j < firingModes[firingMode].firingGroups[i].firingPositions.Length; j++)
                            {
                                InstantiateBullet(bullet, firingModes[firingMode].firingGroups[i].firingPositions[j], firingModes[firingMode].firingGroups[i].bulletType);
                            }
                            lineTimer = firingModes[firingMode].firingGroups[i].cooldown;
                        }
                        break;
                    case PlayerBulletSpriteChanger.BulletType.Arrow:
                        if (arrowTimer <= 0)
                        {
                            for (int j = 0; j < firingModes[firingMode].firingGroups[i].firingPositions.Length; j++)
                            {
                                InstantiateBullet(bullet, firingModes[firingMode].firingGroups[i].firingPositions[j], firingModes[firingMode].firingGroups[i].bulletType);
                            }
                            arrowTimer = firingModes[firingMode].firingGroups[i].cooldown;
                        }
                        break;
                }
            }
        }
    }

    void InstantiateBullet(GameObject bullet, Transform transform, PlayerBulletSpriteChanger.BulletType bulletType)
    {
        GameObject iBullet = Instantiate(bullet, transform);
        iBullet.GetComponent<PlayerBulletSpriteChanger>().ChangeSprite(bulletType);
        Destroy(iBullet, bulletDestroyTimer);
    }

    public void UpgradeFireMode()
    {
        if (firingMode < 3)
        {
            firingMode++;
        }
    }

    bool mustshot = false;
    private void OnShoot(InputAction.CallbackContext ctx)
    {
        mustshot = true;
    }

    private void OnStopShoot(InputAction.CallbackContext ctx)
    {
        mustshot = false;
    }

    private void OnBomb(InputAction.CallbackContext ctx)
    {
        throw new NotImplementedException();
    }
}

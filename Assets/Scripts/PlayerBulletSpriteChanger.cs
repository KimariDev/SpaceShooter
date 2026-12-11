using UnityEngine;

public class PlayerBulletSpriteChanger : MonoBehaviour
{
    [Header("References")]
    [SerializeField] SpriteRenderer sr;
    //[SerializeField] PlayerBulletMovement pbm;

    [Header("Sprites")]
    public BulletSprites[] bulletSprites;

    public enum BulletType
    {
        Circle,
        Line,
        Arrow
    }

    [System.Serializable]
    public class BulletSprites
    {
        public BulletType bulletType;
        public Sprite sprite;
    }

    private void Awake()
    {
        /*if (pbm == null)
        {
            pbm = GetComponent<PlayerBulletMovement>();
        }
        */

        // Only for debug purposes
        /*ChangeSprite(BulletType.Line);
        Debug.Log("Debug bullet type change");
        */
    }

    public void ChangeSprite(BulletType bulletType)
    {
        for (int i = 0; i < bulletSprites.Length; i++)
        {
            if (bulletSprites[i].bulletType == bulletType)
            {
                sr.sprite = bulletSprites[i].sprite;
                //pbm.ChooseBulletMovementType(bulletSprites[i].bulletType);
                break;
            }
        }
    }
}

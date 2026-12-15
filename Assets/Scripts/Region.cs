
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class Region : MonoBehaviour
{
    // Informace, jestli je region zapojený do bitvy.
    public bool IsInBattle { get; private set; }

    private SpriteRenderer spriteRenderer;

    public SpriteRenderer SpriteRenderer
    {
        get
        {
            if (spriteRenderer == null)
            {
                spriteRenderer = GetComponent<SpriteRenderer>();
            }

            return spriteRenderer;
        }
    }


    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }


    // Označí region jako zapojený do bitvy.
    public bool TryStartBattle()
    {
        if (IsInBattle)
        {
            return false;
        }

        IsInBattle = true;

        return true;
    }


    // Uvolní region po skončení bitvy.
    public void EndBattle()
    {
        IsInBattle = false;
    }
}

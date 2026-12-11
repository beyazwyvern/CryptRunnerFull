using UnityEngine;

// Only the visuals of the attack, the damage is done in PlayerCombat
// >the sword picture swings through a half circle in the direction the player faces
// >the arc (the 180 degree half circle) flashes and fades, it shows exactly the area that gets hit
// >both are scaled by the player's attack range, so a longer reach = a bigger sword and arc

// [ExecuteAlways] makes Update also run in the editor, even outside play mode, so the sword and arc resize right away when you change Attack Reach in the Editor

[ExecuteAlways]
public class Sword : MonoBehaviour
{
    [Header("References (already set in the scene)")]
    public PlayerCombat playerCombat;   
    // we read Attack Reach from here
    public SpriteRenderer slashArc;     
    // the half circle picture

    [Header("Timing")]
    [Min(0.01f)] public float swingTime = 0.18f;    
    // seconds for one swing
    [Min(0.01f)] public float arcFadeTime = 0.3f;   
    // seconds until the arc has faded away

    [Tooltip("How visible the arc is right after a swing (0 = invisible, 1 = solid)")]
    [Range(0f, 1f)] public float arcBrightness = 0.6f;

    SpriteRenderer swordRenderer;
    bool swinging = false;
    float swingTimer = 0f;      
    // seconds since the swing started
    float arcTimer = 0f;        
    // seconds until the arc is gone
    float facingAngle = 0f;     
    // the direction of the current swing, in degrees

    void Start()
    {
        // hiding idle sword and arc during play to not obstruct player vision
        if (!Application.isPlaying)
            return;

        swordRenderer = GetComponent<SpriteRenderer>();
        swordRenderer.enabled = false;

        if (slashArc != null)
            slashArc.enabled = false;
    }

    void Update()
    {
        MatchAttackReach();

        // swing animation only runs in Play mode
        if (!Application.isPlaying)
            return;

        AnimateSwing();
        FadeArc();
    }

    // attack, called by PlayerCombat when attack key is pressed
    public void Swing(Vector2 direction)
    {
        // turn the direction (x, y) into an angle in degrees
        // RIGHT = 0 / UP = 90
        facingAngle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        // start the sword swing
        if (swordRenderer == null)
            swordRenderer = GetComponent<SpriteRenderer>();
        swinging = true;
        swingTimer = 0f;
        swordRenderer.enabled = true;
        transform.localRotation = Quaternion.Euler(0f, 0f, facingAngle + 90f);

        // show the arc, turned to face the same way,
        // starts at full alpha transparency and slowly fades into oblivion :D
        if (slashArc != null)
        {
            slashArc.transform.localRotation = Quaternion.Euler(0f, 0f, facingAngle);
            slashArc.enabled = true;
            arcTimer = arcFadeTime;
            SetArcAlpha(arcBrightness);
        }
    }

    // scales the sword and the arc so their length equals attack range
    // sword sprite is 1 unit long at scale 1, so scale = range is at 1:1 accuracy at all times
    void MatchAttackReach()
    {
        if (playerCombat == null)
            return;

        float reach = playerCombat.attackReach;
        Vector3 size = new Vector3(reach, reach, 1f);

        // only change the scale when it is different 
        if (transform.localScale != size)
            transform.localScale = size;

        if (slashArc != null && slashArc.transform.localScale != size)
            slashArc.transform.localScale = size;
    }

    // rotates the sword from 90 degrees to -90 degrees around the facing direction, completing the 180 degree arc
    void AnimateSwing()
    {
        if (!swinging)
            return;

        swingTimer += Time.deltaTime;
        float progress = Mathf.Clamp01(swingTimer / swingTime);    // 0 at the start, 1 at the end

        float angle = facingAngle + Mathf.Lerp(90f, -90f, progress);
        transform.localRotation = Quaternion.Euler(0f, 0f, angle);

        // swing finished, hiding the sword itself
        if (progress >= 1f)
        {
            swinging = false;
            swordRenderer.enabled = false;
        }
    }

    // gradually reduces slash arc alpha value
    void FadeArc()
    {
        if (slashArc == null || arcTimer <= 0f)
            return;

        arcTimer -= Time.deltaTime;

        if (arcTimer <= 0f)
            slashArc.enabled = false;
        else
            SetArcAlpha(arcBrightness * (arcTimer / arcFadeTime));
    }

    // changes only the alpha of the arc's color
    void SetArcAlpha(float alpha)
    {
        Color colour = slashArc.color;
        colour.a = alpha;
        slashArc.color = colour;
    }
}

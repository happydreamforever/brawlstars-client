// FUNCTIONAL RECONSTRUCTION PHASE-5 — recovered contract + conservative runnable behavior.
// Field/signature/layout data is client-derived; method bodies below are functional recovered implementations.
// Original source path recovered from client: Assets/_BrawlStars/Scripts/2018/PlayerController.cs
// Metadata type index: 6938, token: 0x020000B6

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public partial class PlayerController : PersonController
{
    // field PlayerController <Instance>k__BackingField (token 0x040005FD)
    public object AimObstacleLayerMask; // field token 0x040005FE
    public UnityEngine.GameObject hintAttack; // field token 0x040005FF
    public UnityEngine.GameObject hintAttackMouseReverse; // field token 0x04000600
    public UnityEngine.GameObject hintDeactiveSuper; // field token 0x04000601
    public UnityEngine.GameObject hintSuper; // field token 0x04000602
    public UnityEngine.GameObject hintSuperMouseReverse; // field token 0x04000603
    public UnityEngine.GameObject hintWASD; // field token 0x04000604
    public UltimateJoystick moveJoystick; // field token 0x04000605
    public UltimateJoystick attackJoystick; // field token 0x04000606
    public UnityEngine.GameObject deactiveSuper; // field token 0x04000607
    public UnityEngine.UI.Image superFill; // field token 0x04000608
    public UnityEngine.UI.Image superDesktop; // field token 0x04000609
    public UltimateJoystick superJoystick; // field token 0x0400060A
    public float ballisticDistance; // field token 0x0400060B
    public UnityEngine.Quaternion aimRotation; // field token 0x0400060C
    public UnityEngine.Transform aim; // field token 0x0400060D
    public UnityEngine.Transform superAim; // field token 0x0400060E
    public bool aimActivate; // field token 0x0400060F
    public bool superAimActivate; // field token 0x04000610
    public float aimX; // field token 0x04000611
    public float superAimX; // field token 0x04000612
    public bool noTapAim; // field token 0x04000613
    public bool superAimDesktop; // field token 0x04000614
    public SeveralAims severalAims; // field token 0x04000615
    public bool hasSeveralAims; // field token 0x04000616
    public UnityEngine.Vector3 lastFramePosition; // field token 0x04000617
    public UnityEngine.Vector3 startMousePos; // field token 0x04000618
    public UnityEngine.Transform defaultAim; // field token 0x04000619

    private bool attackJoystickWasActive;
    private bool superJoystickWasActive;

    public static PlayerController Instance { get; set; }

    public override void Awake()
    {
        base.Awake();
        Instance = this;
        defaultAim = defaultAim != null ? defaultAim : aim;
        if (PlayersHolder.Instance != null) PlayersHolder.Instance.AddFriend(this);
    }
    public override void Update()
    {
        base.Update();
        if (death) return;

        // Preserve the shipped three-stick control layout and add keyboard/mouse as the
        // desktop input path used by the original WebGL client.
        Vector2 moveAxis = ReadJoystick(moveJoystick);
        // Read the physical keys directly as well as the legacy axes.  The recovered
        // project can be opened with either Input Manager mode and must not depend on
        // a particular editor input setting just to move.
        float keyboardX = (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow) ? 1f : 0f) -
                          (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow) ? 1f : 0f);
        float keyboardY = (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow) ? 1f : 0f) -
                          (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow) ? 1f : 0f);
        if (Mathf.Abs(keyboardX) < 0.001f) keyboardX = Input.GetAxisRaw("Horizontal");
        if (Mathf.Abs(keyboardY) < 0.001f) keyboardY = Input.GetAxisRaw("Vertical");
        moveDirection = moveAxis.sqrMagnitude > 0.001f
            ? new Vector3(moveAxis.x, 0f, moveAxis.y)
            : new Vector3(keyboardX, 0f, keyboardY);
        if (moveDirection.sqrMagnitude > 1f) moveDirection.Normalize();

        bool attackActive = attackJoystick != null && attackJoystick.GetInputActive();
        bool superActive = superJoystick != null && superJoystick.GetInputActive();
        Vector2 attackAxis = ReadJoystick(attackJoystick);
        Vector2 superAxis = ReadJoystick(superJoystick);

        if (attackActive && attackAxis.sqrMagnitude > 0.001f)
        {
            Vector3 dir = new Vector3(attackAxis.x, 0f, attackAxis.y).normalized;
            aimRotation = Quaternion.LookRotation(dir, Vector3.up);
            Aim(dir);
            ballisticDistance = attackDistance;
        }
        else if (superActive && superAxis.sqrMagnitude > 0.001f)
        {
            Vector3 dir = new Vector3(superAxis.x, 0f, superAxis.y).normalized;
            aimRotation = Quaternion.LookRotation(dir, Vector3.up);
            OnSuperPreparationStarted();
            SuperAim(dir);
            ballisticDistance = superDistance;
        }
        else
        {
            Vector3 target;
            if (TryGetPointerWorld(out target))
            {
                Vector3 dir = ReconstructedCombatRuntime.SafeDirection(target - transform.position, transform.forward);
                aimRotation = Quaternion.LookRotation(dir, Vector3.up);
                Aim(dir);
                ballisticDistance = Vector3.Distance(transform.position, target);
            }
        }

        // noTapAim disables the quick auto-aim tap in the shipped client; it must not
        // discard a deliberately dragged attack joystick shot on release.
        if (attackJoystickWasActive && !attackActive)
            Attack(aimRotation, true, ballisticDistance, false, false, null);
        if (superJoystickWasActive && !superActive)
            Attack(aimRotation, true, ballisticDistance, false, true, null);
        attackJoystickWasActive = attackActive;
        superJoystickWasActive = superActive;

        // The recovered gameplay canvas contains a full-screen raycast target, making
        // IsPointerOverGameObject true over the entire arena.  Joystick touches are
        // already separated above, so desktop left click is always the basic attack.
        if (!attackActive && !superActive && Input.GetMouseButtonDown(0))
            Attack(aimRotation, true, ballisticDistance, false, false, null);

        if (!attackActive && !superActive && (Input.GetMouseButtonDown(1) || Input.GetKeyDown(KeyCode.Space)))
        {
            OnSuperPreparationStarted();
            SuperAim(aimRotation * Vector3.forward);
            Attack(aimRotation, true, ballisticDistance, false, true, null);
        }
    }

    private static Vector2 ReadJoystick(UltimateJoystick joystick)
    {
        return joystick != null
            ? new Vector2(joystick.GetHorizontalAxis(), joystick.GetVerticalAxis())
            : Vector2.zero;
    }

    private bool TryGetPointerWorld(out Vector3 point)
    {
        point = transform.position + transform.forward * Mathf.Max(1f, attackDistance);
        var cam = Camera.main;
        if (cam == null) return false;
        Ray ray = cam.ScreenPointToRay(Input.mousePosition);
        Plane plane = new Plane(Vector3.up, transform.position);
        float enter;
        if (!plane.Raycast(ray, out enter)) return false;
        point = ray.GetPoint(enter);
        return true;
    }
    public override void FixedUpdate()
    {
        base.FixedUpdate();
        lastFramePosition = transform.position;
    }
    private void Aim(global::UnityEngine.Vector3 dir)
    {
        aimActivate = true;
        aimDirection = ReconstructedCombatRuntime.SafeDirection(dir, transform.forward);
        if (aim != null)
        {
            aim.gameObject.SetActive(true);
            aim.rotation = Quaternion.LookRotation(aimDirection, Vector3.up);
        }
    }
    private void StopAim()
    {
        aimActivate = false;
        if (aim != null) aim.gameObject.SetActive(false);
    }
    private void SuperAim(global::UnityEngine.Vector3 dir)
    {
        superAimActivate = true;
        aimDirection = ReconstructedCombatRuntime.SafeDirection(dir, transform.forward);
        if (superAim != null)
        {
            superAim.gameObject.SetActive(true);
            superAim.rotation = Quaternion.LookRotation(aimDirection, Vector3.up);
        }
    }
    private void StopSuperAim()
    {
        superAimActivate = false;
        superPreparing = false;
        if (superAim != null) superAim.gameObject.SetActive(false);
    }
    protected override void OnSuperPreparationStarted()
    {
        base.OnSuperPreparationStarted();
        if (deactiveSuper != null) deactiveSuper.SetActive(false);
    }
    public override void Die(bool withSound, bool inGameplay)
    {
        StopAim();
        StopSuperAim();
        base.Die(withSound, inGameplay);
    }
    public override void Spawn(bool afterDie, bool changePlace)
    {
        base.Spawn(afterDie, changePlace);
        if (deactiveSuper != null) deactiveSuper.SetActive(superReady < 1f);
    }
    private void OnTriggerStay(global::UnityEngine.Collider other)
    {
        if (other != null && other.GetComponentInParent<GrassHolder>() != null) inGrass = true;
    }
    private void OnTriggerExit(global::UnityEngine.Collider other)
    {
        if (other != null && other.GetComponentInParent<GrassHolder>() != null) inGrass = false;
    }
    public override void AddSuperCharge(float charge) { base.AddSuperCharge(charge); }
    public override void SuperReady()
    {
        base.SuperReady();
        if (deactiveSuper != null) deactiveSuper.SetActive(false);
        if (superFill != null) superFill.fillAmount = 1f;
    }
    public override void SuperActivate(float distance)
    {
        base.SuperActivate(distance);
        StopSuperAim();
        if (superFill != null) superFill.fillAmount = 0f;
        if (deactiveSuper != null) deactiveSuper.SetActive(true);
    }
    public void SetNewAim(global::UnityEngine.Transform newAim, float newDistance)
    {
        if (newAim != null) aim = newAim;
        SetNewDistance(newDistance);
    }
    public void SetDefaultAim()
    {
        if (defaultAim != null) aim = defaultAim;
        SetDefaultDistance();
    }
}

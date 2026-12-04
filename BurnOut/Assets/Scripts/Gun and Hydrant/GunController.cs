using System.IO.MemoryMappedFiles;
//using UnityEditor.SearchService;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GunController : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private Camera mainCamera;
    [SerializeField] private ParticleSystem hose;
    [SerializeField] private InputActionReference attackAction;
    [SerializeField] private InputActionReference reloadAction;
    [SerializeField] private int maxAmmo;
    [SerializeField] private int ammoPerSecond;
    [field: SerializeField]public int ammo { get; private set; }
    //private bool reloading;

    public bool firing { get; private set; }
    [SerializeField] private float reloadSpeed; //how long it takes to reload
    [SerializeField] private ReloadBar ReloadBar;
    public Slider ammoSlider;

    private void Awake()
    {
        mainCamera = Camera.main;
        attackAction.action.started += OnHoseStarted;
        attackAction.action.canceled += OnHoseStopped;
       //reloadAction.action.performed += OnReaoad;

        firing = false;
        ammo = maxAmmo;
        //reloading = false;

        ammoSlider.maxValue = maxAmmo;
        ammoSlider.value = ammo;
        
    }
    // Update is called once per frame
    void Update()
    {
        // end early if dialogue is playing  
        if (DialogueManager.Instance != null)
        {
            if (DialogueManager.Instance.DialogueIsPlaying) return;
        }
        
        Vector2 mouseScreenPosition = Mouse.current.position.ReadValue();
        Ray ray = mainCamera.ScreenPointToRay(mouseScreenPosition);
        Plane groundPlane = new Plane(Vector3.up, transform.position);
        if (groundPlane.Raycast(ray, out float rayDistance))
        {
            Vector3 targetPoint = ray.GetPoint(rayDistance);
            Vector3 lookDirection = targetPoint - transform.position;
            lookDirection.y = 0;
            // removed because player now rotates
            //if (lookDirection != Vector3.zero)
            //{
            //    transform.rotation = Quaternion.LookRotation(-lookDirection);
            //}
        }
        
        ammoSlider.value = ammo;
    }

    private void FixedUpdate()
    {
        if (firing)
        {
            //fixes jittering in ammo slider while at max ammo and under hydrant
            if (!(FireHydrant.inHydrantRange && ammo == maxAmmo)) ammo--; ScoreData.incrementWater(1.65f*Time.deltaTime);
            if (ammo <= 0)
            {
                ammo = 0;
                hose.Stop();
                AudioManager.StopHose();
                firing = false;
            }
        }
        if (FireHydrant.inHydrantRange && ammo < maxAmmo) ammo += ammoPerSecond;
    }

    private void OnHoseStarted(InputAction.CallbackContext context)
    {
        // end early if dialogue is playing  
        if (DialogueManager.Instance != null)
        {
            if (DialogueManager.Instance.DialogueIsPlaying) return;
        }

        if (!hose.isPlaying && ammo > 0 && !FireHydrant.isHydrantPickedUp)
        {
            firing = true;
            hose.Play();
            AudioManager.PlayHose();
        }
    }

    private void OnHoseStopped(InputAction.CallbackContext context)
    {
        if(hose.isPlaying) hose.Stop(); AudioManager.StopHose();
        firing = false;
    }


    /*
     * Preserving these methods in case we decided to go back to reloading later
     * 
     * private void OnReaoad(InputAction.CallbackContext context)
     {
         if (!reloading && FireHydrant.inHydrantRange && !FireHydrant.isHydrantPickedUp) 
         {            
             reloading = true;
             ReloadBar.reload();
             Invoke(nameof(ReloadComplete), reloadSpeed);
         }

     }

     private void ReloadComplete()
     {
         ammo = maxAmmo;
         reloading = false;
     }
    */
    private void OnDestroy()
    {
        attackAction.action.started -= OnHoseStarted;
        attackAction.action.canceled -= OnHoseStopped;
        //reloadAction.action.performed -= OnReaoad;
    }
}

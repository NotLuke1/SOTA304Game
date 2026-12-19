using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class sc_actionController : MonoBehaviour
{
    [HeaderAttribute("Taking Photo Stats")]
    [SerializeField] private float photoPreviewFOVMult;
    [SerializeField] private float photoPreviewMaxDistanceMult;
    [SerializeField] private float photoChargeSpeed;
    [SerializeField] private float cameraFlashDuration;
    [SerializeField] private float cameraCooldown;
    [SerializeField] private float minimumChargeDuration;
    public enum flashDurationMode
    {
        Proportional,
        Constant
    }
    [SerializeField] private flashDurationMode flashDurationChoice;

    [HeaderAttribute("Linked Objects")]
    [SerializeField] private InputActionAsset inputActions;
    [SerializeField] private GameObject photoViewObject;
    [SerializeField] private GameObject flashlightViewObject;
    [SerializeField] private GameObject cameraFlashObject;
    [SerializeField] private sc_movementController playerMovementScript;
    [SerializeField] private SpriteRenderer darkOverlaySprite;
    [SerializeField] private GameObject monsterObject;
    [SerializeField] private int visibleLayer;


    private float flashlightViewDistanceConst;
    private void Start()
    {
        flashlightViewDistanceConst = flashlightViewObject.GetComponent<sc_fieldOfView>().getViewDistance();
        photoViewObject.GetComponent<sc_fieldOfView>().setFOV(flashlightViewObject.GetComponent<sc_fieldOfView>().getFOV() * photoPreviewFOVMult);
        photoViewObject.GetComponent<sc_fieldOfView>().setViewDistance(flashlightViewObject.GetComponent<sc_fieldOfView>().getViewDistance());
    }

    private void Update()
    {

    }


    private Coroutine photoPreview;
    private bool canTakePhoto = true;
    private bool photoButtonReleased = false;
    public void OnTakePhoto(InputAction.CallbackContext context)
    {
        if (canTakePhoto)
        {
            if (context.started)
            {

                flashlightViewObject.GetComponent<MeshRenderer>().enabled = false;
                photoViewObject.GetComponent<MeshRenderer>().enabled = true;
                GetComponent<sc_movementController>().setCurrentView(photoViewObject.GetComponent<sc_fieldOfView>());
                photoButtonReleased = false;
                photoPreview = StartCoroutine(PhotoPreview());
                canTakePhoto = false;

            }
        }

        if (context.canceled)
        {
            photoButtonReleased = true;
            //StopCoroutine(photoPreview);
            //flashlightViewObject.GetComponent<MeshRenderer>().enabled = true;
            //photoViewObject.GetComponent<MeshRenderer>().enabled = false;
            //GetComponent<sc_movementController>().setCurrentView(flashlightViewObject.GetComponent<sc_fieldOfView>());

            //photoTaken();
        }
        
        

        
    }

    IEnumerator PhotoPreview()
    {
        sc_fieldOfView fovScript = photoViewObject.GetComponent<sc_fieldOfView>();
        fovScript.setViewDistance(0);

        float heldDuration = 0;
        while ((fovScript.getViewDistance() <= flashlightViewDistanceConst * photoPreviewMaxDistanceMult) && (!photoButtonReleased || (photoButtonReleased && heldDuration < minimumChargeDuration )))
        {
            float tempSize = fovScript.getViewDistance() + photoChargeSpeed * Time.deltaTime;
            tempSize = Mathf.Clamp(tempSize, 0, flashlightViewDistanceConst * photoPreviewMaxDistanceMult);
            fovScript.setViewDistance(tempSize);
            yield return null;
            heldDuration += Time.deltaTime;
        }

        photoTaken((heldDuration * photoChargeSpeed) / (flashlightViewDistanceConst * photoPreviewMaxDistanceMult));
        
    }


    private void photoTaken(float chargeFraction)
    {
        if (flashDurationChoice == flashDurationMode.Constant)
        {
            StartCoroutine(playCameraFlash2(1));
        }
        else if (flashDurationChoice == flashDurationMode.Proportional)
        {
            StartCoroutine(playCameraFlash2(Mathf.Clamp(chargeFraction, 0 , 1)));
        }
       
        StartCoroutine(playCameraCooldown());
    }

    IEnumerator playCameraFlash()
    {

        photoViewObject.GetComponent<MeshRenderer>().enabled = false;
        cameraFlashObject.GetComponent<MeshRenderer>().enabled = true;
        GetComponent<sc_movementController>().setCurrentView(cameraFlashObject.GetComponent<sc_fieldOfView>());

        yield return new WaitForSeconds(cameraFlashDuration);


        cameraFlashObject.GetComponent<MeshRenderer>().enabled = false;
        flashlightViewObject.GetComponent<MeshRenderer>().enabled = true;
        GetComponent<sc_movementController>().setCurrentView(flashlightViewObject.GetComponent<sc_fieldOfView>());
    }

    //Coroutine that is called when the photo button is released.
    IEnumerator playCameraFlash2(float finalChargeFraction)
    {
        photoViewObject.GetComponent<MeshRenderer>().enabled = false;
        flashlightViewObject.GetComponent<MeshRenderer>().enabled = true;
        GetComponent<sc_movementController>().setCurrentView(flashlightViewObject.GetComponent<sc_fieldOfView>());

        Debug.Log("Photo Quality is: " + (int)(photoViewObject.GetComponent<sc_fieldOfView>().photoQuality * 100) + "%");

        int startLayer = monsterObject.gameObject.layer;
        monsterObject.gameObject.layer = visibleLayer;

        float targetAlpha = darkOverlaySprite.color.a;
        Color tempColor = new Color(darkOverlaySprite.color.r, darkOverlaySprite.color.g, darkOverlaySprite.color.b, targetAlpha * (1 - finalChargeFraction));
        darkOverlaySprite.color = tempColor;
        float counter = cameraFlashDuration * (1-finalChargeFraction);
        while (counter < cameraFlashDuration)
        {
            counter += Time.deltaTime;
            float tempAlpha = (Time.deltaTime / cameraFlashDuration) * targetAlpha;
            tempAlpha = Mathf.Clamp(tempAlpha, 0, targetAlpha);
            tempColor = new Color(darkOverlaySprite.color.r, darkOverlaySprite.color.g, darkOverlaySprite.color.b, darkOverlaySprite.color.a + tempAlpha);
            darkOverlaySprite.color = tempColor;
            yield return null;
        }

       monsterObject.gameObject.layer = startLayer;

    }

    IEnumerator playCameraCooldown()
    {
        yield return new WaitForSeconds(cameraCooldown);
        canTakePhoto = true;
        Debug.Log("off cd");
    }


}

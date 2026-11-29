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

    [HeaderAttribute("Linked Objects")]
    [SerializeField] private InputActionAsset inputActions;
    [SerializeField] private GameObject photoViewObject;
    [SerializeField] private GameObject flashlightViewObject;
    [SerializeField] private GameObject cameraFlashObject;
    [SerializeField] private sc_movementController playerMovementScript;
    [SerializeField] private SpriteRenderer darkOverlaySprite;
    [SerializeField] private GameObject monsterObject;

    private float flashlightViewDistanceConst;
    private void Start()
    {
        flashlightViewDistanceConst = flashlightViewObject.GetComponent<sc_fieldOfView>().getViewDistance();
        photoViewObject.GetComponent<sc_fieldOfView>().setFOV(flashlightViewObject.GetComponent<sc_fieldOfView>().getFOV() * photoPreviewFOVMult);
        photoViewObject.GetComponent<sc_fieldOfView>().setViewDistance(flashlightViewObject.GetComponent<sc_fieldOfView>().getViewDistance());
    }



    private Coroutine photoPreview;
    private bool canTakePhoto = true;
    public void OnTakePhoto(InputAction.CallbackContext context)
    {
        if (canTakePhoto)
        {
            if (context.started)
            {

                flashlightViewObject.GetComponent<MeshRenderer>().enabled = false;
                photoViewObject.GetComponent<MeshRenderer>().enabled = true;
                GetComponent<sc_movementController>().setCurrentView(photoViewObject.GetComponent<sc_fieldOfView>());
                photoPreview = StartCoroutine(PhotoPreview());
            }
            else if (context.canceled)
            {
                canTakePhoto = false;
                StopCoroutine(photoPreview);
                //flashlightViewObject.GetComponent<MeshRenderer>().enabled = true;
                //photoViewObject.GetComponent<MeshRenderer>().enabled = false;
                //GetComponent<sc_movementController>().setCurrentView(flashlightViewObject.GetComponent<sc_fieldOfView>());

                photoTaken();
            }
        }
        

        
    }

    IEnumerator PhotoPreview()
    {
        sc_fieldOfView fovScript = photoViewObject.GetComponent<sc_fieldOfView>();
        fovScript.setViewDistance(0);

        while (fovScript.getViewDistance() < flashlightViewDistanceConst * photoPreviewMaxDistanceMult)
        {
            float tempFOV = fovScript.getViewDistance() + photoChargeSpeed * Time.deltaTime;
            tempFOV = Mathf.Clamp(tempFOV, 0, flashlightViewDistanceConst * photoPreviewMaxDistanceMult);
            fovScript.setViewDistance(tempFOV);
            yield return null;
        }
        
    }


    private void photoTaken()
    {
        StartCoroutine(playCameraFlash2());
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

    IEnumerator playCameraFlash2()
    {
        photoViewObject.GetComponent<MeshRenderer>().enabled = false;
        flashlightViewObject.GetComponent<MeshRenderer>().enabled = true;
        GetComponent<sc_movementController>().setCurrentView(flashlightViewObject.GetComponent<sc_fieldOfView>());

        monsterObject.gameObject.layer = 0;

        float targetAlpha = darkOverlaySprite.color.a;
        Color tempColor = new Color(darkOverlaySprite.color.r, darkOverlaySprite.color.g, darkOverlaySprite.color.b, 0);
        darkOverlaySprite.color = tempColor;
        float counter = 0;
        while (counter < cameraFlashDuration)
        {
            counter += Time.deltaTime;
            float tempAlpha = (Time.deltaTime / cameraFlashDuration) * targetAlpha;
            tempColor = new Color(darkOverlaySprite.color.r, darkOverlaySprite.color.g, darkOverlaySprite.color.b, darkOverlaySprite.color.a + tempAlpha);
            darkOverlaySprite.color = tempColor;
            yield return null;
        }

       monsterObject.gameObject.layer = 8;

    }

    IEnumerator playCameraCooldown()
    {
        yield return new WaitForSeconds(cameraCooldown);
        canTakePhoto = true;
        Debug.Log("off cd");
    }
}

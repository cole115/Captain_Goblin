using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class MainCamera : MonoBehaviour
{
    Camera mainCamera;
    public GameObject target;
    public float camSpeed = 4f;

    private Vector3 camOffset = new Vector3(0, 0, -10);

    public float minX = 0f;
    public float maxX = 18.2f;


    float shakeAmount = 0.03f;
    float shakeTime = 0;

    public bool isGameFinished = false;

    private void Start()
    {
        transform.position = camOffset;
        mainCamera = GetComponent<Camera>();
    }

    private void Update()
    {
        if (isGameFinished) return;
        if (shakeTime >0 )
        {
            transform.position = transform.position + (Vector3)Random.insideUnitCircle * shakeAmount;
            shakeTime -= Time.deltaTime;
        }
    }



    private void LateUpdate()
    {
        if (isGameFinished) return;
        if (target != null)
        {
            if(shakeTime <=0)
            {
                shakeTime = 0;

                Vector3 camPos = target.transform.position + camOffset;

                camPos.x = Mathf.Clamp(camPos.x, minX, maxX);
                camPos.y = 0;


                transform.position = Vector3.Lerp(transform.position, camPos, camSpeed * Time.deltaTime);
            }
           
        }
    }
    


    public void VibrateScreen(float time)
    {
        shakeTime = time;
    }

    public void TriggerCloseUp(Vector2 vector)
    {
        StartCoroutine(CloseUpCoroutine(vector));
    }


    public IEnumerator CloseUpCoroutine(Vector3 closeUpTarget)
    {
        Vector3 oriPos = transform.position;
        Vector3 targetPos = closeUpTarget + new Vector3(0, 0, -10);
        float elapsed = 0f;
        while(elapsed <1f)
        {
            transform.position = Vector3.Lerp(oriPos, targetPos, elapsed);
            mainCamera.orthographicSize = Mathf.Lerp(5, 2, elapsed);
            elapsed += Time.deltaTime * 1.2f;
            
            yield return null;
        }
    }


    public IEnumerator SkillZoom()
    {
        float elapsed = 0;
        float duration = 0.05f;
        while(elapsed < duration)
        {
            mainCamera.orthographicSize = Mathf.Lerp(5, 4.8f, Mathf.SmoothStep(0f, 1f, elapsed/duration));
            elapsed += Time.deltaTime;
            yield return null;
        }
        mainCamera.orthographicSize = 4;

        elapsed = 0;
        while (elapsed < duration) 
        {
            mainCamera.orthographicSize = Mathf.Lerp(4.8f, 5, Mathf.SmoothStep(0f, 1f, elapsed / duration));
            elapsed += Time.deltaTime;
            yield return null;
        }
        mainCamera.orthographicSize = 5;
    }
}

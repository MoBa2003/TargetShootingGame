using System;
using UnityEngine;
using Random = UnityEngine.Random;
using System.Collections;

public class target : MonoBehaviour
{

    public float moveInterval = 3f;
    public Transform player;
    public float timer = 2.5f;
    public SpawnTarget area;
    public float minDistance = 10f;      
    public int maxTryCount = 20; 
    public float moveDuration = 0.5f;
    private Coroutine moveRoutine;
    
    
     
    public float shooted_timer = 0f;
    public float fallDuration = 2.5f; 
   
    private Rigidbody rb;
    public float hitForce = 0.1f;
    public float hitTorque =0.1f;
    public bool Shooted = false;

    public AudioSource target_audiosource;
    public AudioClip hit_effect;
    public AudioClip fall_effect;

    public void fall_sound_effect()
    {
        target_audiosource.PlayOneShot(fall_effect);
    }
    
    private void Start()
    {
        target_audiosource = GetComponent<AudioSource>();
        if (player == null)
        {
            GameObject playerObj = GameObject.FindWithTag("Player");
            if (playerObj != null)
            {
                player = playerObj.transform;
            }
        }
        area = FindAnyObjectByType<SpawnTarget>();
        rb = GetComponent<Rigidbody>();
        // ChangePosition();
    }

    public void Enable_physics()
    {
        rb.isKinematic = false;
        rb.useGravity = true;
    }

    public void Disable_physics()
    {
        rb.isKinematic = true;
        rb.useGravity = false;
    }
    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= moveInterval&&Shooted==false)
        {
            ChangePosition();
        }
        
        if (Shooted)
        {
            shooted_timer += Time.deltaTime;
            if (shooted_timer >= fallDuration)
            {
                Shooted = false;
                shooted_timer = 0f;
                timer = 0f;
                ChangePosition();
            }
        }
       
    }

    public void TakeDamage(float dmg, Vector3 hitPoint, Vector3 hitDirection)
    {
        target_audiosource.PlayOneShot(hit_effect);
        GameUIManager ui = FindObjectOfType<GameUIManager>();
        if (ui != null)
        {
            ui.AddHit();
        }
        rb.AddForce(hitDirection * hitForce, ForceMode.Impulse);
        rb.AddTorque(Vector3.right * hitTorque, ForceMode.Impulse);
    }
    

    public void ChangePosition()
    {
        Disable_physics();
        Vector3 newPos;
        int tries = 0;

        do
        {
            newPos = area.GetRandomPosition();
            tries++;

            
            if (tries > maxTryCount)
                break;

        } while (Vector3.Distance(newPos, player.position) < minDistance);

        gameObject.transform.position = newPos;
        if (player != null)
        {
            transform.LookAt(player);
        }
        timer = 0f;
        Invoke("Enable_physics",0.65f);
        
        
        // MoveSmooth(newPos);
        // rb.isKinematic = false;
        // rb.useGravity = true;
    }
    
   

    public void MoveSmooth(Vector3 newPosition)
    {
        if (moveRoutine != null)
            StopCoroutine(moveRoutine);

        moveRoutine = StartCoroutine(MoveToPosition(newPosition));
    }

    private IEnumerator MoveToPosition(Vector3 targetPos)
    {
        Vector3 startPos = transform.position;
        float elapsed = 0f;

        while (elapsed < moveDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / moveDuration;
            
            t = Mathf.SmoothStep(0f, 1f, t);

            transform.position = Vector3.Lerp(startPos, targetPos, t);
           
            yield return null;
        }

        transform.position = targetPos;
        if (player != null)
        {
            transform.LookAt(player);
        }
    }
    
}

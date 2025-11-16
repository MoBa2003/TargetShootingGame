using System;
using UnityEngine;

public class GunShoot : MonoBehaviour
{
   public float damage = 10f;
   public float impactForce = 100f;
   public float range = 10f;
   public float firingrate = 1f;

   public Camera FPSCam;
   public float nexttimetofire = 0f;
   
   public AudioSource gunAudioSource;
   public AudioClip shotclip;
   public AudioClip reloadclip;
   public SimpleShoot shooter_anim;
   public void Start()
   {
      gunAudioSource = GetComponent<AudioSource>();
      shooter_anim = FindAnyObjectByType<SimpleShoot>();
      
   }

   public void Update()
   {
      if (Input.GetButtonDown("Fire1") && Time.time > nexttimetofire)
      {
         nexttimetofire = Time.time + 1f / firingrate;
         shooter_anim.shooting_anim();
         Shoot();
      }
      
   }

   void ReloadSound()
   {
      gunAudioSource.PlayOneShot(reloadclip);
   }
   void Shoot()
   {
      gunAudioSource.PlayOneShot(shotclip);
      Invoke("ReloadSound",0.25f);
      RaycastHit hit;
      if (Physics.Raycast(FPSCam.transform.position, FPSCam.transform.forward, out hit, range))
      {
         target mytarget = hit.transform.GetComponent<target>();
         if (mytarget != null)
         {
            if (mytarget.Shooted == false)
            {
               Vector3 hitDirection = FPSCam.transform.forward;
               Vector3 hitPoint = hit.point;
               mytarget.Shooted = true;
               mytarget.TakeDamage(damage, hitPoint, hitDirection);
            }
         }
      }
   }
}

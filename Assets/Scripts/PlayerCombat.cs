using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MyGame.Player
{
    public class PlayerCombat : MonoBehaviour
    {
        [System.Serializable]
        public class GunPoints
        {
            [Tooltip("Kéo vật thể con ở mũi tàu vào đây")]
            public GameObject centralGun;
            [Tooltip("Kéo vật thể con bên trái tàu vào đây")]
            public GameObject leftGun;
            [Tooltip("Kéo vật thể con bên phải tàu vào đây")]
            public GameObject rightGun;

            [HideInInspector] public ParticleSystem leftGunVFX, rightGunVFX, centralGunVFX;
        }

        [Header("Cấu hình bắn")]
        [Tooltip("Số viên đạn bắn ra mỗi giây")]
        public float fireRate = 5f;
        [Tooltip("Kéo Prefab viên đạn vào đây")]
        public GameObject projectileObject;
        [Range(1, 4)] public int weaponPower = 1;

        public GunPoints guns;
        private float nextFire;

        public static PlayerCombat instance;

        private void Awake()
        {
            if (instance == null) instance = this;
        }

        private void Start()
        {
            // Tự động lấy hiệu ứng hạt nếu có gắn vào nòng súng
            if (guns.leftGun) guns.leftGunVFX = guns.leftGun.GetComponent<ParticleSystem>();
            if (guns.rightGun) guns.rightGunVFX = guns.rightGun.GetComponent<ParticleSystem>();
            if (guns.centralGun) guns.centralGunVFX = guns.centralGun.GetComponent<ParticleSystem>();
        }

        private void Update()
        {
            // Nhấn chuột trái hoặc Space để bắn
            if ((Input.GetMouseButton(0) || Input.GetKey(KeyCode.Space)) && Time.time > nextFire)
            {
                MakeAShot();
                nextFire = Time.time + 1f / fireRate;
            }
        }

        void MakeAShot()
        {
            if (!projectileObject)
            {
                Debug.LogWarning("LỖI: Bạn chưa kéo Prefab đạn vào mục Projectile Object!");
                return;
            }

            // Theo Weapon Power mà tạo số lượng đạn tương ứng
            switch (weaponPower)
            {
                case 1:
                    if (guns.centralGun) CreateLazerShot(projectileObject, guns.centralGun.transform.position, Vector3.zero);
                    if (guns.centralGunVFX) guns.centralGunVFX.Play();
                    break;
                case 2:
                    if (guns.leftGun) CreateLazerShot(projectileObject, guns.leftGun.transform.position, Vector3.zero);
                    if (guns.rightGun) CreateLazerShot(projectileObject, guns.rightGun.transform.position, Vector3.zero);
                    if (guns.leftGunVFX) guns.leftGunVFX.Play();
                    if (guns.rightGunVFX) guns.rightGunVFX.Play();
                    break;
                case 3:
                    if (guns.centralGun) CreateLazerShot(projectileObject, guns.centralGun.transform.position, Vector3.zero);
                    if (guns.rightGun) CreateLazerShot(projectileObject, guns.rightGun.transform.position, new Vector3(0, 0, -5));
                    if (guns.leftGun) CreateLazerShot(projectileObject, guns.leftGun.transform.position, new Vector3(0, 0, 5));
                    if (guns.leftGunVFX) guns.leftGunVFX.Play();
                    if (guns.rightGunVFX) guns.rightGunVFX.Play();
                    break;
                case 4:
                    if (guns.centralGun) CreateLazerShot(projectileObject, guns.centralGun.transform.position, Vector3.zero);
                    if (guns.rightGun) CreateLazerShot(projectileObject, guns.rightGun.transform.position, new Vector3(0, 0, -5));
                    if (guns.leftGun) CreateLazerShot(projectileObject, guns.leftGun.transform.position, new Vector3(0, 0, 5));
                    if (guns.leftGun) CreateLazerShot(projectileObject, guns.leftGun.transform.position, new Vector3(0, 0, 15));
                    if (guns.rightGun) CreateLazerShot(projectileObject, guns.rightGun.transform.position, new Vector3(0, 0, -15));
                    if (guns.leftGunVFX) guns.leftGunVFX.Play();
                    if (guns.rightGunVFX) guns.rightGunVFX.Play();
                    break;
            }
        }

        void CreateLazerShot(GameObject lazer, Vector3 pos, Vector3 rot)
        {
            // Tạo viên đạn
            GameObject bullet = Instantiate(lazer, pos, Quaternion.Euler(rot));

            // DÒNG QUAN TRỌNG: Gán máy bay làm cha để đạn di chuyển theo máy bay
            bullet.transform.SetParent(this.transform);
        }
    }
}
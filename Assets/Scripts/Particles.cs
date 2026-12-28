using UnityEngine;

public class Particle : MonoBehaviour
{
    [SerializeField] private ParticleSystem particleSys;
    void Update()
    {
        if (Input.GetMouseButton(0))
        {
            var mouseScreenPos = Input.mousePosition;
            var mouseWorldPos = Camera.main.ScreenToWorldPoint(mouseScreenPos);
            var fw = Instantiate(particleSys, mouseWorldPos, Quaternion.identity);
            var parSysMain = fw.GetComponent<ParticleSystem>().main;
            parSysMain.stopAction = ParticleSystemStopAction.Destroy;
        }
    }
}

using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class RespawnPlayer : MonoBehaviour
{
    [SerializeField] private float _deathAnimationTime;
    [SerializeField] private float _diveSpeed;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            var currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
            StartCoroutine(AnimateDeathRoutine(other.transform, _deathAnimationTime, currentSceneIndex));
        }
    }

    private IEnumerator AnimateDeathRoutine(Transform dyingObject, float animationTime, int sceneIndex)
    {
        var remainingTime = animationTime;

        dyingObject.GetComponent<Rigidbody>().isKinematic = true;
        dyingObject.GetComponent<Collider>().enabled = false;

        while (remainingTime > 0)
        {
            remainingTime -= Time.deltaTime;
            dyingObject.Translate(Vector3.down * _diveSpeed * Time.deltaTime, Space.World);

            yield return null;
        }

        SceneManager.LoadScene(sceneIndex);
    }
}

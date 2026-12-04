
using System.Collections;
using UnityEngine;

public class BallController : MonoBehaviour
{
    [Header("Physics Settings")]
    public float bounceSpeed = 5.5f;

    [Header("Speed Settings")]
    public float speedThreshold = 1.5f;

    [Tooltip("Скорость, при которой начинается изменение цвета.")]
    public float colorStartThreshold = 3f;

    [Header("Color Settings")]
    public Color slowColor = Color.red;

    [Tooltip("Скорость перехода цвета. Чем больше число, тем быстрее переход.")]
    [Range(0.1f, 10f)]
    public float colorTransitionSpeed = 2f;

    private Rigidbody rb;
    private Renderer ballRenderer;

    private Color originalColor;

    private bool isBelowThreshold = false;
    private float belowThresholdStartTime;

    private Coroutine colorCoroutine;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        ballRenderer = GetComponent<Renderer>();

        // Запоминаем первоначальный цвет
        originalColor = ballRenderer.material.color;

        // Начальный прыжок
        rb.linearVelocity = Vector3.up * bounceSpeed;
    }

    private void FixedUpdate()
    {
        float currentSpeed = rb.linearVelocity.magnitude;

        // Начинаем менять цвет заранее
        if (currentSpeed < colorStartThreshold &&
            colorCoroutine == null &&
            !isBelowThreshold)
        {
            colorCoroutine = StartCoroutine(ChangeColor(slowColor));
        }

        // Фиксируем момент пересечения основного порога
        if (currentSpeed < speedThreshold && !isBelowThreshold)
        {
            isBelowThreshold = true;

            belowThresholdStartTime = Time.time;

            Debug.Log("Speed is below threshold!");

            StartCoroutine(WaitForSpeedRecovery());
        }
    }

    private IEnumerator WaitForSpeedRecovery()
    {
        // Цикл с постусловием do-while
        do
        {
            yield return new WaitForFixedUpdate();

        } while (rb.linearVelocity.magnitude < speedThreshold);

        // Вычисляем время нахождения ниже порога
        float elapsedTime = Time.time - belowThresholdStartTime;

        // Плавно возвращаем первоначальный цвет
        if (colorCoroutine != null)
        {
            StopCoroutine(colorCoroutine);
        }

        colorCoroutine = StartCoroutine(ChangeColor(originalColor));

        Debug.Log("Time below threshold: " + elapsedTime.ToString("F2") + " seconds");

        isBelowThreshold = false;
    }

    // Метод плавного изменения цвета
    private IEnumerator ChangeColor(Color targetColor)
    {
        Color startColor = ballRenderer.material.color;
        float progress = 0f;

        while (progress < 1f)
        {
            progress += Time.deltaTime * colorTransitionSpeed;

            ballRenderer.material.color = Color.Lerp(
                startColor,
                targetColor,
                Mathf.Clamp01(progress)
            );

            yield return null;
        }

        ballRenderer.material.color = targetColor;
        colorCoroutine = null;
    }

    private void OnCollisionEnter(Collision collision)
    {
        // Проверяем, что мяч коснулся поверхности снизу
        if (collision.contacts.Length > 0 &&
            collision.contacts[0].normal.y > 0.5f)
        {
            // Создаём новый отскок
            float variation = Random.Range(0.97f, 1.03f);

            rb.linearVelocity = new Vector3(
                0f,
                bounceSpeed * variation,
                0f
            );
        }
    }
}

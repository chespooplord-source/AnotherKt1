
using UnityEngine;

public class CubeSorter : MonoBehaviour
{
    [Header("Cubes")]
    public GameObject[] cubes;

    [Header("Settings")]
    public float spacing = 0.5f;

    private bool isSorted = false;

    private void Start()
    {
        isSorted = false;
    }

    // Сортировка кубов
    [ContextMenu("Sort Cubes")]
    public void SortCubes()
    {
        if (cubes == null || cubes.Length == 0)
        {
            Debug.LogWarning("No cubes assigned!");
            return;
        }

        // BubbleSort
        for (int i = 0; i < cubes.Length - 1; i++)
        {
            for (int j = 0; j < cubes.Length - i - 1; j++)
            {
                if (GetVolume(cubes[j]) < GetVolume(cubes[j + 1]))
                {
                    GameObject temp = cubes[j];
                    cubes[j] = cubes[j + 1];
                    cubes[j + 1] = temp;
                }
            }
        }

        ArrangeCubes();

        Debug.Log("Cubes sorted!");
    }

    // Получение объёма куба
    private float GetVolume(GameObject cube)
    {
        if (cube == null)
            return -1f;

        Vector3 size = cube.transform.localScale;

        return Mathf.Abs(size.x * size.y * size.z);
    }

    // Расстановка кубов в линию
    private void ArrangeCubes()
    {
        float totalWidth = 0f;

        // Считаем общую ширину всех кубов
        foreach (GameObject cube in cubes)
        {
            if (cube != null)
            {
                totalWidth += GetWidth(cube);
            }
        }

        // Добавляем промежутки
        totalWidth += spacing * (cubes.Length - 1);

        // Начальная позиция
        float currentX = -totalWidth / 2f;

        foreach (GameObject cube in cubes)
        {
            if (cube == null)
                continue;

            float width = GetWidth(cube);

            // Ставим куб по центру его места
            float x = currentX + width / 2f;

            // Высота зависит от размера куба
            float y = cube.transform.localScale.y / 2f;

            cube.transform.position = new Vector3(
                x,
                y,
                0f
            );

            currentX += width + spacing;
        }
    }

    // Получение ширины куба
    private float GetWidth(GameObject cube)
    {
        Renderer cubeRenderer = cube.GetComponent<Renderer>();

        if (cubeRenderer != null)
            return cubeRenderer.bounds.size.x;

        return Mathf.Abs(cube.transform.localScale.x);
    }

    // Случайное расположение кубов
    public void RandomizeCubes()
    {
        foreach (GameObject cube in cubes)
        {
            if (cube == null)
                continue;

            float randomX = Random.Range(-5f, 5f);
            float randomZ = Random.Range(-3f, 3f);

            float y = cube.transform.localScale.y / 2f;

            cube.transform.position = new Vector3(
                randomX,
                y,
                randomZ
            );
        }

        Debug.Log("Cubes randomized!");
    }

    // Переключение между сортировкой и случайным расположением
    public void ToggleSort()
    {
        if (isSorted)
        {
            RandomizeCubes();
            isSorted = false;
        }
        else
        {
            SortCubes();
            isSorted = true;
        }
    }
}

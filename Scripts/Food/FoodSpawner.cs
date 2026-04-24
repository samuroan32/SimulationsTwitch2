using System.Collections.Generic;
using EvolutionSim.Creatures;
using UnityEngine;

namespace EvolutionSim.FoodSystem
{
    /// <summary>
    /// Управляет созданием и учётом еды.
    /// </summary>
    public class FoodSpawner : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Food foodPrefab;

        [Header("Spawn")]
        [SerializeField] private int initialFoodCount = 120;
        [SerializeField] private float mapHalfSize = 25f;
        [SerializeField] private float yLevel = 0.5f;
        [SerializeField] private bool respawnOnConsume = true;

        private readonly List<Food> _foods = new List<Food>();

        public int FoodCount => _foods.Count;

        public void Configure(float halfSize)
        {
            mapHalfSize = halfSize;
        }

        public void ResetFood()
        {
            for (int i = _foods.Count - 1; i >= 0; i--)
            {
                if (_foods[i] != null)
                {
                    Destroy(_foods[i].gameObject);
                }
            }

            _foods.Clear();

            for (int i = 0; i < initialFoodCount; i++)
            {
                SpawnOneFood();
            }
        }

        public Food FindNearestFood(Vector3 position, float visionRadius)
        {
            Food nearest = null;
            float bestSqr = float.MaxValue;
            float visionSqr = visionRadius * visionRadius;

            for (int i = _foods.Count - 1; i >= 0; i--)
            {
                Food food = _foods[i];
                if (food == null)
                {
                    _foods.RemoveAt(i);
                    continue;
                }

                float sqr = (food.transform.position - position).sqrMagnitude;
                if (sqr <= visionSqr && sqr < bestSqr)
                {
                    bestSqr = sqr;
                    nearest = food;
                }
            }

            return nearest;
        }

        public bool TryConsume(Food targetFood, Creature eater, out float gainedEnergy)
        {
            gainedEnergy = 0f;

            if (targetFood == null)
            {
                return false;
            }

            int index = _foods.IndexOf(targetFood);
            if (index < 0)
            {
                return false;
            }

            gainedEnergy = targetFood.energyValue;
            _foods.RemoveAt(index);
            Destroy(targetFood.gameObject);

            if (respawnOnConsume)
            {
                SpawnOneFood();
            }

            return true;
        }

        private void SpawnOneFood()
        {
            if (foodPrefab == null)
            {
                Debug.LogError("FoodSpawner: Food Prefab is missing.");
                return;
            }

            Vector3 pos = new Vector3(
                Random.Range(-mapHalfSize, mapHalfSize),
                yLevel,
                Random.Range(-mapHalfSize, mapHalfSize)
            );

            Food food = Instantiate(foodPrefab, pos, Quaternion.identity, transform);
            _foods.Add(food);
        }
    }
}

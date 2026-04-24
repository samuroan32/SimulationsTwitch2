using System.Collections.Generic;
using System.Linq;
using EvolutionSim.AI;
using EvolutionSim.Creatures;
using EvolutionSim.FoodSystem;
using EvolutionSim.UI;
using UnityEngine;

namespace EvolutionSim.Core
{
    /// <summary>
    /// Главный управляющий класс: запускает поколения, селекцию, мутации и обновление UI.
    /// </summary>
    public class SimulationManager : MonoBehaviour
    {
        [Header("Population")]
        [SerializeField] private Creature creaturePrefab;
        [SerializeField] private int populationSize = 50;
        [SerializeField] private float generationDuration = 60f;
        [Range(0.05f, 0.9f)]
        [SerializeField] private float topSelectionPercent = 0.2f;

        [Header("Evolution")]
        [Range(0f, 1f)]
        [SerializeField] private float mutationRate = 0.08f;
        [SerializeField] private float mutationStrength = 0.2f;
        [SerializeField] private int elitismCount = 2;

        [Header("Map")]
        [SerializeField] private float mapHalfSize = 25f;
        [SerializeField] private float creatureYLevel = 0.5f;

        [Header("References")]
        [SerializeField] private FoodSpawner foodSpawner;
        [SerializeField] private SimulationUI simulationUI;

        private readonly List<Creature> _creatures = new List<Creature>();
        private int _generation = 0;
        private float _timer = 0f;

        private float _bestFitness;
        private float _avgFitness;
        private float _avgSpeed;
        private float _avgVision;

        public bool IsGenerationRunning { get; private set; }

        private void Start()
        {
            if (creaturePrefab == null)
            {
                Debug.LogError("SimulationManager: Creature prefab not assigned.");
                enabled = false;
                return;
            }

            if (foodSpawner == null)
            {
                Debug.LogError("SimulationManager: FoodSpawner not assigned.");
                enabled = false;
                return;
            }

            foodSpawner.Configure(mapHalfSize);
            StartNewRandomGeneration();
        }

        private void Update()
        {
            if (!IsGenerationRunning)
            {
                return;
            }

            _timer += Time.deltaTime;
            UpdateRuntimeStats();

            if (_timer >= generationDuration)
            {
                EndGenerationAndEvolve();
            }

            simulationUI?.SetRuntimeData(
                _generation,
                Mathf.Max(0f, generationDuration - _timer),
                _creatures.Count(c => c != null && c.IsAlive),
                _bestFitness,
                _avgFitness,
                _avgSpeed,
                _avgVision,
                foodSpawner.FoodCount
            );
        }

        public Vector3 ClampToMap(Vector3 position)
        {
            position.x = Mathf.Clamp(position.x, -mapHalfSize, mapHalfSize);
            position.z = Mathf.Clamp(position.z, -mapHalfSize, mapHalfSize);
            position.y = creatureYLevel;
            return position;
        }

        private void StartNewRandomGeneration()
        {
            _generation = 1;
            _timer = 0f;
            IsGenerationRunning = true;

            foodSpawner.ResetFood();
            ClearCreatures();

            for (int i = 0; i < populationSize; i++)
            {
                Genome genome = Genome.CreateRandom(Brain.WeightsCount);
                SpawnCreature(genome);
            }
        }

        private void EndGenerationAndEvolve()
        {
            IsGenerationRunning = false;

            var scored = new List<(Genome genome, float fitness)>();
            for (int i = 0; i < _creatures.Count; i++)
            {
                if (_creatures[i] == null) continue;

                _creatures[i].FreezeFitness();
                float fitness = _creatures[i].ComputeFitness(true);
                scored.Add((_creatures[i].Genome.Clone(), fitness));
            }

            if (scored.Count == 0)
            {
                Debug.LogWarning("No creatures to evolve from. Restarting random generation.");
                StartNewRandomGeneration();
                return;
            }

            scored = scored.OrderByDescending(s => s.fitness).ToList();

            _bestFitness = scored[0].fitness;
            _avgFitness = scored.Average(s => s.fitness);

            int selectCount = Mathf.Max(1, Mathf.RoundToInt(populationSize * topSelectionPercent));
            List<Genome> parents = scored.Take(selectCount).Select(s => s.genome).ToList();

            List<Genome> nextGen = new List<Genome>(populationSize);

            // Элитизм: несколько лучших проходят без мутаций.
            int elites = Mathf.Min(elitismCount, parents.Count, populationSize);
            for (int i = 0; i < elites; i++)
            {
                nextGen.Add(parents[i].Clone());
            }

            // Остальные - потомки лучших с мутациями.
            while (nextGen.Count < populationSize)
            {
                Genome selected = parents[Random.Range(0, parents.Count)].Clone();
                selected.Mutate(mutationRate, mutationStrength);
                nextGen.Add(selected);
            }

            _generation++;
            _timer = 0f;

            foodSpawner.ResetFood();
            ClearCreatures();

            for (int i = 0; i < nextGen.Count; i++)
            {
                SpawnCreature(nextGen[i]);
            }

            IsGenerationRunning = true;
        }

        private void SpawnCreature(Genome genome)
        {
            Vector3 spawnPos = new Vector3(
                Random.Range(-mapHalfSize, mapHalfSize),
                creatureYLevel,
                Random.Range(-mapHalfSize, mapHalfSize)
            );

            Creature creature = Instantiate(creaturePrefab, spawnPos, Quaternion.identity, transform);
            creature.Initialize(genome, this, foodSpawner);
            _creatures.Add(creature);
        }

        private void ClearCreatures()
        {
            for (int i = _creatures.Count - 1; i >= 0; i--)
            {
                if (_creatures[i] != null)
                {
                    Destroy(_creatures[i].gameObject);
                }
            }
            _creatures.Clear();
        }

        private void UpdateRuntimeStats()
        {
            var alive = _creatures.Where(c => c != null && c.IsAlive).ToList();
            if (alive.Count == 0)
            {
                _avgSpeed = 0f;
                _avgVision = 0f;
                return;
            }

            _avgSpeed = alive.Average(c => c.Genome.moveSpeed);
            _avgVision = alive.Average(c => c.Genome.visionRadius);
            _bestFitness = alive.Max(c => c.ComputeFitness(false));
            _avgFitness = alive.Average(c => c.ComputeFitness(false));
        }
    }
}

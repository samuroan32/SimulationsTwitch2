using EvolutionSim.AI;
using EvolutionSim.Core;
using EvolutionSim.FoodSystem;
using UnityEngine;

namespace EvolutionSim.Creatures
{
    /// <summary>
    /// Логика существа в рамках одного поколения.
    /// </summary>
    public class Creature : MonoBehaviour
    {
        [Header("Energy")]
        [SerializeField] private float maxEnergy = 100f;
        [SerializeField] private float passiveEnergyDrain = 1.2f;
        [SerializeField] private float movementEnergyDrain = 0.4f;
        [SerializeField] private float starvationPenaltyPerSecond = 0.8f;

        [Header("Movement")]
        [SerializeField] private float eatDistance = 1.1f;

        private SimulationManager _simulationManager;
        private FoodSpawner _foodSpawner;
        private Genome _genome;
        private Brain _brain;
        private Renderer _renderer;

        private float _energy;
        private float _aliveTime;
        private float _starvationTime;
        private bool _isAlive;

        private int _foodEaten;
        private float _cachedFitness;
        private bool _fitnessFrozen;

        public Genome Genome => _genome;
        public bool IsAlive => _isAlive;
        public float Energy => _energy;
        public int FoodEaten => _foodEaten;
        public float AliveTime => _aliveTime;

        public void Initialize(Genome genome, SimulationManager manager, FoodSpawner foodSpawner)
        {
            _genome = genome;
            _brain = new Brain(_genome.brainWeights);
            _simulationManager = manager;
            _foodSpawner = foodSpawner;

            _energy = maxEnergy * 0.9f;
            _aliveTime = 0f;
            _starvationTime = 0f;
            _foodEaten = 0;
            _cachedFitness = 0f;
            _fitnessFrozen = false;
            _isAlive = true;

            if (_renderer == null)
            {
                _renderer = GetComponentInChildren<Renderer>();
            }

            if (_renderer != null)
            {
                _renderer.material.color = _genome.color;
            }
        }

        private void Update()
        {
            if (_simulationManager == null || !_simulationManager.IsGenerationRunning || !_isAlive)
            {
                return;
            }

            float dt = Time.deltaTime;
            _aliveTime += dt;

            Food nearestFood = _foodSpawner.FindNearestFood(transform.position, _genome.visionRadius);

            Vector3 toFood = Vector3.zero;
            float distanceNorm = 1f;
            if (nearestFood != null)
            {
                toFood = nearestFood.transform.position - transform.position;
                distanceNorm = Mathf.Clamp01(toFood.magnitude / Mathf.Max(0.1f, _genome.visionRadius));
            }

            Vector3 dirNorm = toFood == Vector3.zero ? Vector3.zero : toFood.normalized;
            float energyNorm = Mathf.Clamp01(_energy / maxEnergy);
            float hunger = 1f - energyNorm;

            float[] inputs =
            {
                dirNorm.x,
                dirNorm.z,
                distanceNorm,
                energyNorm,
                hunger
            };

            Vector3 brainOut = _brain.Evaluate(inputs);
            Vector3 brainMove = new Vector3(brainOut.x, 0f, brainOut.z);
            float randomCoef = Mathf.Clamp01((brainOut.y + 1f) * 0.5f) * _genome.wanderFactor;

            Vector2 random2D = Random.insideUnitCircle * randomCoef;
            Vector3 randomMove = new Vector3(random2D.x, 0f, random2D.y);

            Vector3 moveDir = (brainMove + randomMove);
            if (moveDir.sqrMagnitude > 1f)
            {
                moveDir.Normalize();
            }

            float currentSpeed = _genome.moveSpeed * (0.5f + hunger * 0.5f);
            Vector3 delta = moveDir * currentSpeed * dt;
            transform.position += delta;
            transform.position = _simulationManager.ClampToMap(transform.position);

            if (moveDir.sqrMagnitude > 0.001f)
            {
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(moveDir), dt * 8f);
            }

            // Расход энергии: базовый + движение.
            _energy -= passiveEnergyDrain * dt;
            _energy -= movementEnergyDrain * delta.magnitude;

            if (hunger > 0.7f)
            {
                _starvationTime += dt;
                _energy -= starvationPenaltyPerSecond * dt;
            }

            // Попытка съесть еду.
            if (nearestFood != null)
            {
                float sqrDist = (nearestFood.transform.position - transform.position).sqrMagnitude;
                if (sqrDist <= eatDistance * eatDistance && _foodSpawner.TryConsume(nearestFood, this, out float baseGain))
                {
                    float gain = baseGain * _genome.energyEfficiency;
                    _energy = Mathf.Clamp(_energy + gain, 0f, maxEnergy);
                    _foodEaten++;
                    _starvationTime = Mathf.Max(0f, _starvationTime - 2f);
                }
            }

            if (_energy <= 0f)
            {
                _energy = 0f;
                _isAlive = false;
                FreezeFitness();
            }
        }

        public float ComputeFitness(bool freeze)
        {
            if (_fitnessFrozen)
            {
                return _cachedFitness;
            }

            float fitness = 0f;
            fitness += _foodEaten * 120f;
            fitness += _aliveTime * 1.8f;
            fitness += _energy * 0.6f;
            fitness -= _starvationTime * 2.2f;

            if (!_isAlive)
            {
                fitness -= 40f;
            }

            if (freeze)
            {
                _cachedFitness = fitness;
                _fitnessFrozen = true;
            }

            return fitness;
        }

        public void FreezeFitness()
        {
            if (_fitnessFrozen)
            {
                return;
            }

            _cachedFitness = ComputeFitness(false);
            _fitnessFrozen = true;
        }
    }
}

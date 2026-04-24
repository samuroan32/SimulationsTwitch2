using System;
using UnityEngine;

namespace EvolutionSim.Creatures
{
    /// <summary>
    /// Геном существа: набор наследуемых параметров + веса мозга.
    /// </summary>
    [Serializable]
    public class Genome
    {
        [Header("Body")]
        public float moveSpeed;
        public float visionRadius;
        public float wanderFactor;
        public float energyEfficiency;

        [Header("Visual")]
        public Color color;

        [Header("Brain")]
        public float[] brainWeights;

        public Genome Clone()
        {
            return new Genome
            {
                moveSpeed = moveSpeed,
                visionRadius = visionRadius,
                wanderFactor = wanderFactor,
                energyEfficiency = energyEfficiency,
                color = color,
                brainWeights = (float[])brainWeights.Clone()
            };
        }

        public static Genome CreateRandom(int brainWeightsCount)
        {
            var g = new Genome
            {
                moveSpeed = UnityEngine.Random.Range(1.5f, 7.5f),
                visionRadius = UnityEngine.Random.Range(3f, 16f),
                wanderFactor = UnityEngine.Random.Range(0.05f, 1.0f),
                energyEfficiency = UnityEngine.Random.Range(0.6f, 1.6f),
                color = new Color(
                    UnityEngine.Random.Range(0.2f, 1f),
                    UnityEngine.Random.Range(0.2f, 1f),
                    UnityEngine.Random.Range(0.2f, 1f)
                ),
                brainWeights = new float[brainWeightsCount]
            };

            for (int i = 0; i < g.brainWeights.Length; i++)
            {
                g.brainWeights[i] = UnityEngine.Random.Range(-1f, 1f);
            }

            return g;
        }

        public void Mutate(float mutationRate, float mutationStrength)
        {
            if (UnityEngine.Random.value < mutationRate)
            {
                moveSpeed += UnityEngine.Random.Range(-mutationStrength, mutationStrength) * 2.0f;
            }

            if (UnityEngine.Random.value < mutationRate)
            {
                visionRadius += UnityEngine.Random.Range(-mutationStrength, mutationStrength) * 4.0f;
            }

            if (UnityEngine.Random.value < mutationRate)
            {
                wanderFactor += UnityEngine.Random.Range(-mutationStrength, mutationStrength);
            }

            if (UnityEngine.Random.value < mutationRate)
            {
                energyEfficiency += UnityEngine.Random.Range(-mutationStrength, mutationStrength);
            }

            // Небольшая мутация цвета
            if (UnityEngine.Random.value < mutationRate)
            {
                color.r = Mathf.Clamp01(color.r + UnityEngine.Random.Range(-mutationStrength, mutationStrength));
                color.g = Mathf.Clamp01(color.g + UnityEngine.Random.Range(-mutationStrength, mutationStrength));
                color.b = Mathf.Clamp01(color.b + UnityEngine.Random.Range(-mutationStrength, mutationStrength));
            }

            for (int i = 0; i < brainWeights.Length; i++)
            {
                if (UnityEngine.Random.value < mutationRate)
                {
                    brainWeights[i] += UnityEngine.Random.Range(-mutationStrength, mutationStrength) * 2f;
                }
            }

            // Ограничиваем параметры после мутаций
            moveSpeed = Mathf.Clamp(moveSpeed, 0.5f, 12f);
            visionRadius = Mathf.Clamp(visionRadius, 1.5f, 25f);
            wanderFactor = Mathf.Clamp01(wanderFactor);
            energyEfficiency = Mathf.Clamp(energyEfficiency, 0.2f, 2.5f);
        }
    }
}

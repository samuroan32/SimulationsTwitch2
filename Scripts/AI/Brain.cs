using System;
using UnityEngine;

namespace EvolutionSim.AI
{
    /// <summary>
    /// Простая полносвязная сеть 5 -> 8 -> 3.
    /// Весы полностью задаются геномом (без градиентного обучения).
    /// </summary>
    [Serializable]
    public class Brain
    {
        public const int InputSize = 5;
        public const int HiddenSize = 8;
        public const int OutputSize = 3;

        public static int WeightsCount =>
            (InputSize * HiddenSize) + HiddenSize +
            (HiddenSize * OutputSize) + OutputSize;

        private readonly float[] _weights;

        public Brain(float[] weights)
        {
            if (weights == null || weights.Length != WeightsCount)
            {
                throw new ArgumentException($"Brain expected {WeightsCount} weights, got {(weights == null ? 0 : weights.Length)}");
            }

            _weights = weights;
        }

        public Vector3 Evaluate(float[] inputs)
        {
            if (inputs == null || inputs.Length != InputSize)
            {
                throw new ArgumentException($"Brain expected {InputSize} inputs");
            }

            float[] hidden = new float[HiddenSize];
            float[] output = new float[OutputSize];

            int idx = 0;

            // Input -> Hidden
            for (int h = 0; h < HiddenSize; h++)
            {
                float sum = 0f;
                for (int i = 0; i < InputSize; i++)
                {
                    sum += inputs[i] * _weights[idx++];
                }

                // bias
                sum += _weights[idx++];
                hidden[h] = Mathf.Tanh(sum);
            }

            // Hidden -> Output
            for (int o = 0; o < OutputSize; o++)
            {
                float sum = 0f;
                for (int h = 0; h < HiddenSize; h++)
                {
                    sum += hidden[h] * _weights[idx++];
                }

                // bias
                sum += _weights[idx++];
                output[o] = Mathf.Tanh(sum);
            }

            // x, z, randomCoef
            return new Vector3(output[0], 0f, output[1]) + Vector3.up * output[2];
        }
    }
}

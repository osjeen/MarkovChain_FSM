using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class Softmax
{
    public static float[] Calculate(IReadOnlyList<float> scores)
    {
        // Overflow 방지
        float max = scores.Max();

        float[] exp = new float[scores.Count];
        float sum = 0f;

        for (int i = 0; i < scores.Count; i++)
        {
            exp[i] = Mathf.Exp(scores[i] - max);
            sum += exp[i];
        }

        for (int i = 0; i < exp.Length; i++)
            exp[i] /= sum;

        return exp;
    }

    public static int Sample(float[] probabilities)
    {
        float r = UnityEngine.Random.value;

        float cumulative = 0f;

        for (int i = 0; i < probabilities.Length; i++)
        {
            cumulative += probabilities[i];

            if (r <= cumulative)
                return i;
            }

        return probabilities.Length - 1;
    }
}
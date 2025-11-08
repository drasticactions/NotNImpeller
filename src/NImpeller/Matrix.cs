// <copyright file="Matrix.cs" company="Drastic Actions">
// Copyright (c) Drastic Actions. All rights reserved.
// </copyright>

namespace Impeller;

/// <summary>
/// Represents a 4×4 transformation matrix.
/// </summary>
/// <remarks>
/// <para>
/// A Matrix is used for 2D and 3D transformations including translation, rotation, scaling, and skewing.
/// Matrices are stored in column-major order matching OpenGL conventions.
/// </para>
/// <para>
/// The matrix elements are indexed as:
/// <code>
/// [ m0  m4  m8   m12 ]
/// [ m1  m5  m9   m13 ]
/// [ m2  m6  m10  m14 ]
/// [ m3  m7  m11  m15 ]
/// </code>
/// </para>
/// </remarks>
public struct Matrix
{
    /// <summary>
    /// The matrix elements in column-major order (16 floats).
    /// </summary>
    public float[] M;

    /// <summary>
    /// Initializes a new instance of the <see cref="Matrix"/> struct with the specified elements.
    /// </summary>
    /// <param name="m">A 16-element array containing matrix values in column-major order.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="m"/> is null.</exception>
    /// <exception cref="ArgumentException">Thrown when <paramref name="m"/> length is not 16.</exception>
    public Matrix(float[] m)
    {
        ArgumentNullException.ThrowIfNull(m);
        if (m.Length != 16)
        {
            throw new ArgumentException($"Matrix must contain exactly 16 elements. Provided: {m.Length} elements.", nameof(m));
        }

        M = m;
    }

    /// <summary>
    /// Creates an identity matrix (no transformation).
    /// </summary>
    /// <returns>A 4×4 identity matrix.</returns>
    public static Matrix CreateIdentity()
    {
        return new Matrix(new float[]
        {
            1, 0, 0, 0,
            0, 1, 0, 0,
            0, 0, 1, 0,
            0, 0, 0, 1,
        });
    }

    /// <summary>
    /// Creates a 2D scale matrix.
    /// </summary>
    /// <param name="sx">Scale factor along the X axis.</param>
    /// <param name="sy">Scale factor along the Y axis.</param>
    /// <returns>A scale transformation matrix.</returns>
    public static Matrix CreateScale(float sx, float sy)
    {
        return new Matrix(new float[]
        {
            sx, 0, 0, 0,
            0, sy, 0, 0,
            0, 0, 1, 0,
            0, 0, 0, 1,
        });
    }

    /// <summary>
    /// Creates a 2D translation matrix.
    /// </summary>
    /// <param name="tx">Translation along the X axis.</param>
    /// <param name="ty">Translation along the Y axis.</param>
    /// <returns>A translation matrix.</returns>
    public static Matrix CreateTranslation(float tx, float ty)
    {
        return new Matrix(new float[]
        {
            1, 0, 0, 0,
            0, 1, 0, 0,
            0, 0, 1, 0,
            tx, ty, 0, 1,
        });
    }

    /// <summary>
    /// Creates a 2D rotation matrix.
    /// </summary>
    /// <param name="angleRadians">Rotation angle in radians.</param>
    /// <returns>A rotation matrix.</returns>
    public static Matrix CreateRotation(float angleRadians)
    {
        float cos = MathF.Cos(angleRadians);
        float sin = MathF.Sin(angleRadians);

        return new Matrix(new float[]
        {
            cos, sin, 0, 0,
            -sin, cos, 0, 0,
            0, 0, 1, 0,
            0, 0, 0, 1,
        });
    }

    /// <summary>
    /// Creates a 2D skew transformation matrix.
    /// </summary>
    /// <param name="skewX">Skew factor along the X axis (affects Y coordinates).</param>
    /// <param name="skewY">Skew factor along the Y axis (affects X coordinates).</param>
    /// <returns>A skew transformation matrix.</returns>
    public static Matrix CreateSkew(float skewX, float skewY)
    {
        return new Matrix(new float[]
        {
            1, skewX, 0, 0,
            skewY, 1, 0, 0,
            0, 0, 1, 0,
            0, 0, 0, 1,
        });
    }

    /// <summary>
    /// Multiplies this matrix by another matrix (this * other).
    /// Matrix multiplication is not commutative: A * B != B * A.
    /// </summary>
    /// <param name="other">The matrix to multiply with.</param>
    /// <returns>The resulting matrix from the multiplication.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="other"/> is null.</exception>
    public Matrix Multiply(Matrix other)
    {
        ArgumentNullException.ThrowIfNull(other);

        var result = new float[16];

        // Column-major 4x4 matrix multiplication
        for (int col = 0; col < 4; col++)
        {
            for (int row = 0; row < 4; row++)
            {
                float sum = 0;
                for (int k = 0; k < 4; k++)
                {
                    sum += M[k * 4 + row] * other.M[col * 4 + k];
                }
                result[col * 4 + row] = sum;
            }
        }

        return new Matrix(result);
    }

    /// <summary>
    /// Determines whether the specified matrix is equal to the current matrix.
    /// </summary>
    /// <param name="other">The matrix to compare with the current matrix.</param>
    /// <returns>true if the specified matrix is equal to the current matrix; otherwise, false.</returns>
    public bool Equals(Matrix other)
    {
        if (other.M == null)
            return false;

        for (int i = 0; i < 16; i++)
        {
            if (Math.Abs(M[i] - other.M[i]) > 1e-6f)
                return false;
        }

        return true;
    }

    /// <summary>
    /// Determines whether the specified object is equal to the current matrix.
    /// </summary>
    /// <param name="obj">The object to compare with the current matrix.</param>
    /// <returns>true if the specified object is equal to the current matrix; otherwise, false.</returns>
    public override bool Equals(object? obj)
    {
        return obj is Matrix other && Equals(other);
    }

    /// <summary>
    /// Returns the hash code for this matrix.
    /// </summary>
    /// <returns>A hash code for the current matrix.</returns>
    public override int GetHashCode()
    {
        HashCode hash = new HashCode();
        foreach (var value in M)
        {
            hash.Add(value);
        }
        return hash.ToHashCode();
    }

    /// <summary>
    /// Determines whether two matrices are equal.
    /// </summary>
    /// <param name="left">The first matrix to compare.</param>
    /// <param name="right">The second matrix to compare.</param>
    /// <returns>true if the matrices are equal; otherwise, false.</returns>
    public static bool operator ==(Matrix left, Matrix right)
    {
        return left.Equals(right);
    }

    /// <summary>
    /// Determines whether two matrices are not equal.
    /// </summary>
    /// <param name="left">The first matrix to compare.</param>
    /// <param name="right">The second matrix to compare.</param>
    /// <returns>true if the matrices are not equal; otherwise, false.</returns>
    public static bool operator !=(Matrix left, Matrix right)
    {
        return !left.Equals(right);
    }
}

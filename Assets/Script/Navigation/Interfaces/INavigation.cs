using UnityEngine;

public interface INavigation
{
    bool SetDestination(Vector3 destination);
    void Stop();
    void Resume();
    void ResetPath();

    bool HasPath { get; }
    bool HasValidPath { get; }
    bool HasPartialPath { get; }
    bool HasReachedDestination { get; }
    bool IsMoving { get; }

    float Speed { get; set; }
    float StoppingDistance { get; set; }
    Vector3 Velocity { get; }
    float Acceleration { get; set; }
    float AngularSpeed { get; set; }
    bool Warp(Vector3 position);
    float RemainingDistance { get; }
    bool TryGetValidPosition(Vector3 position, float horizontalRange, float verticalRange, out Vector3 validPosition);
}
public interface IZombieTarget
{
    bool IsTargetDead { get; }
    void ReceiveZombieDamage(float amount);
}

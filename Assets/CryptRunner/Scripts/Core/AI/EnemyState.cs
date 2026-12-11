namespace RogueMini.Core
{
    // all states of the enemy state machine
    public enum EnemyState { Idle, Chase, Dead }

    // what the brain tells the enemy to do this frame
    public enum EnemyAction { None, MoveTowardPlayer }
}

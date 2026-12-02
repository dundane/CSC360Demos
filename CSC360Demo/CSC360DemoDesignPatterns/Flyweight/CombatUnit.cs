namespace CSC360DemoDesignPatterns.Flyweight;
public class CombatUnit {
  public CombatUnit(string name, IFlyweightSoldier soldierType) { 
  Name = name;
    SoldierTypeCommon = soldierType;
  }
  public string Name { get; set; }
  public IFlyweightSoldier SoldierTypeCommon { get; set; }
}

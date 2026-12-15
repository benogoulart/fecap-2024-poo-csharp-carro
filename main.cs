using System;

class Program {
  public static void Main (string[] args) {
    Car meuCarro = new Car("Totoya", "Corolau", "1020", "1000000", "2");
    meuCarro.placa = "ACB7T9G";
    meuCarro.Acelerar(60);
  }
}
using System;
class Car
{
  string marca;
  string modelo;
  int ano;
  int potencia;
  double velocidadeAtual;
}
  public Car(string mrc, string model, int ano, int pot, double vel)
{
  this.marca = mrc;
  this.modelo = model;
  this.ano = ano;
  this.potencia = mrc;
}

  public void Acelerar(double vel)
{
  this.velocidadeAtual += vel;
  Console.Writeline($"Velocidade Atual = {this.velocidadeAtual}");
  
}
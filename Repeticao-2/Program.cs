/*
1. Desenvolver um algoritmo que efetue a soma de todos
os números ímpares que são múltiplos de três e que se
encontram no conjunto dos números de 1 até 500.
*/
/*
int soma = 0;
for(int num = 1; num <= 500; num++ ){

    if(num % 2 != 0 && num % 3 == 0){
        soma += num;
    }
}
Console.WriteLine($"{soma}");
*/
/*
2. A potenciação é uma operação matemática que
representa o processo de multiplicar um número por ele
mesmo várias vezes, usando um expoente ou índice. Diante
disso, faça um programa que leia a base (b) e a potência (n)
e calcule a potenciação (bn) usando repetição.
  Exemplo: 23 = 2 * 2 * 2
*/
/*
double b, n, bn = 1;
Console.WriteLine("Digite a base:");
b = double.Parse(Console.ReadLine());
Console.WriteLine("Digite a potência:");
n = double.Parse(Console.ReadLine());

for(int contador = 1; contador <= n; contador++){
    bn = bn * b;
}
Console.WriteLine($"Resultado: {bn}");
*/
/*
3. Faça um algoritmo para ler dois inteiros positivos e
calcular o MDC (Máximo Divisor Comum) e o MMC
(Mínimo Múltiplo Comum) entre eles e escrever na tela.
MDC
  Pesquise sobre Algoritmo de Euclides no Wikipédia
MMC
  MMC = (a*b) / MDC(a, b)
Exemplo:
  12 e 18
  MDC = 6 e MMC = 36

*/

int num1, num2, resultado = 0, mmc;

Console.WriteLine("Digite a numero 1:");
num1 = int.Parse(Console.ReadLine());
Console.WriteLine("Digite a numero 2:");
num2 = int.Parse(Console.ReadLine());

while(num2 > 0){
    resultado = num2;
    num2 = num1 % num2;
    num1 = resultado;
}
mmc = (num1*num2)/resultado;

Console.WriteLine($"MDC: {resultado} MMC: {mmc}");
namespace Projeto
{
    public class Funcoes
    {
        public static double CalcularValorFinal1(double valorCompra, double desconto)
        {
            double total = valorCompra - desconto;
            return total;
        }
    }
}

 namespace Projeto
{
    public class Funcoes
    {
        public static double CalcularValorFinal2(double valorCompra, double porcentagemDesconto)
        {
            double valorDesconto = valorCompra * (porcentagemDesconto / 100);
            double total = valorCompra - valorDesconto;
            return total;
        }
    }
}

namespace Projeto
{
    public class Funcoes
    {
        public static double ConverterKgParaGramas(double kg)
        {
            return kg * 1000; 
        }
    }
}

namespace Projeto
{
    public class Funcoes
    {
        public static double ConverterReaisParaDolar(double reais)
        {
            double cotacao = 5.16;
            return reais / cotacao;
        }
    }
}

namespace Projeto
{
    public class Funcoes
    {
        public static int CalcularParadas(int capacidadeTanque, int consumo, int distancia)
        {
           
            int kmPorTanque = capacidadeTanque * consumo;

           
            int paradas = distancia / kmPorTanque;

           
            if (distancia % kmPorTanque != 0 || distancia % kmPorTanque == 0)
            {
                paradas += 1;
            }

            return paradas;
        }
    }
}

namespace Projeto
{
    public class Funcoes
    {
        public static double CalcularTotalAcai(int quantidade)
        {
            double valorAcai = 13.50; 
            double total = quantidade * valorAcai;
            return total;
        }
    }
}

namespace Projeto
{
    public class Funcoes
    {
        public static double CalcularTotalAcai(int qtdPequeno, int qtdMedio, int qtdGrande)
        {
            double valorPequeno = 13.50;
            double valorMedio = 15.00;
            double valorGrande = 17.50;

            double total = (qtdPequeno * valorPequeno) +
                           (qtdMedio * valorMedio) +
                           (qtdGrande * valorGrande);

            return total;
        }
    }
}

namespace Projeto
{
    public class Funcoes
    {
        public static double CalcularTotalAcai(int qtdPequeno, int qtdMedio, int qtdGrande, double descontoPercentual)
        {
            double valorPequeno = 13.50;
            double valorMedio = 15.00;
            double valorGrande = 17.50;

      
            double total = (qtdPequeno * valorPequeno) +
                           (qtdMedio * valorMedio) +
                           (qtdGrande * valorGrande);

          
            total = total - (total * (descontoPercentual / 100));

            return total;
        }
    }
}

namespace Projeto
{
    public class Funcoes
    {
        public static double CalcularSalarioLiquido(double salarioBase, double bonusPercentual, double descontos)
        {
            double bonus = salarioBase * (bonusPercentual / 100);
            double salarioLiquido = salarioBase + bonus - descontos;
            return salarioLiquido;
        }
    }
}

namespace Projeto
{
    public class Funcoes
    {
        public static bool EstaComFebre(double temperatura)
        {
            return temperatura >= 37.3;
        }
    }
}
namespace Projeto
{
    public class Funcoes
    {
        public static double CalcularMedia(double nota1, double nota2, double nota3)
        {
            return (nota1 + nota2 + nota3) / 3;
        }

        public static bool Passou(double media)
        {
            return media >= 6.0;
        }
    }
}

namespace Projeto
{
    public class Funcoes
    {
        public static double CalcularArea(double baseRetangulo, double alturaRetangulo)
        {
            return baseRetangulo * alturaRetangulo;
        }

        public static bool MesmaArea(double area1, double area2)
        {
            return area1 == area2;
        }
    }
}

namespace Projeto
{
    public class Funcoes
    {
        public static bool EhPar(int numero)
        {
            return numero % 2 == 0;
        }
    }
}
namespace Projeto
{
    public class Funcoes
    {
        public static bool RespostaCorreta(string resposta)
        {
            return resposta.Trim().ToLower() == "ross";
        }
    }
}

namespace Projeto
{
    public class Funcoes
    {
        public static bool PodeAtravessar(string corSemaforo)
        {
            
            return corSemaforo.Trim().ToLower() == "verde";
        }
    }
}

namespace Projeto
{
    public class Funcoes
    {
        public static double CalcularIMC(double peso, double altura)
        {
            return peso / (altura * altura);
        }

        public static bool EstaAcimaDoPesoIdeal(double imc)
        {
            return imc >= 25.0;
        }
    }
}


namespace Projeto
{
    public class Funcoes
    {
        public static int CalcularTempoLeitura(int totalPaginas, int tempoPorPagina)
        {
            return totalPaginas * tempoPorPagina;
        }
    }
}

namespace Projeto
{
    public class Funcoes
    {
        public static bool PrecisaAbastecer(double capacidadeTanque, double combustivelAtual)
        {
            return combustivelAtual <= (capacidadeTanque / 4);
        }
    }
}

using System;

namespace Projeto
{
    public class Funcoes
    {
        public static double CalcularVolumeCilindro(double diametro, double altura)
        {
            double raio = diametro / 2;
            return Math.PI * raio * raio * altura;
        }

        public static bool CabeNoOutroCilindro(double volume1, double volume2)
        {
          
            return volume1 <= volume2;
        }
    }
}

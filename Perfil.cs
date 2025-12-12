using System;
using System.Collections.Generic;
using System.Linq;

namespace PERFIL_de_curso_10_12_25
{
    public class Perfil
    {
        public string Nome { get; set; }
        public int Pontuacao { get; set; }

        public void Apresentacao()
        {
            Console.WriteLine("Olá, seja bem-vindo(a) ao teste RIASEC!");
            Console.WriteLine("");
            Console.Write("Por favor, insira o seu nome: ");
            Nome = Console.ReadLine();
            Console.WriteLine("");
            Console.WriteLine($"Olá {Nome}! Comece a responder as perguntas.");
            Console.WriteLine("");
            Console.WriteLine("Para cada item, marque o quanto você se identifica: 0 – Nada a ver 1 – Pouco 2 – Parcialmente 3 – Bastante 4 – Totalmente");
        }

        public void Incrementar(int escolha)
        {
            if (escolha >= 0 && escolha <= 4)
            {
                Pontuacao += escolha;
            }
        }

     
        public void MaiorVetor(int[] vetor, int ver1, int ver2, int ver3, int ver4, int ver5, int ver6)
        {
            int maior = vetor.Max();

            List<string> perfis = new List<string>();

            if (ver1 == maior) perfis.Add("Realista");
            if (ver2 == maior) perfis.Add("Investigativo");
            if (ver3 == maior) perfis.Add("Artístico");
            if (ver4 == maior) perfis.Add("Social");
            if (ver5 == maior) perfis.Add("Empreendedor");
            if (ver6 == maior) perfis.Add("Convencional");

            Console.WriteLine("Resultado Final");
            
            Console.WriteLine($"Maior pontuação: {maior}");
            Console.WriteLine($"Você possui o(s) seguinte(s) perfil(is): {string.Join(", ", perfis)}");
            Console.WriteLine("");

            foreach (var perfil in perfis)
            {
                Console.WriteLine($"Cursos recomendados para o perfil {perfil}:");

                switch (perfil)
                {
                    case "Realista":
                        Console.WriteLine("  Mecânica - Automação - Usinagem - Eletricidade");
                        break;

                    case "Investigativo":
                        Console.WriteLine(" - Tecnologia da Informação - Eletroeletrônica - Manutenção");
                        break;

                    case "Artístico":
                        Console.WriteLine(" - Design de Produto - Impressão 3D - Comunicação Visual");
                        break;

                    case "Social":
                        Console.WriteLine(" - Segurança do Trabalho - Saúde Ocupacional - Educação");
                        break;

                    case "Empreendedor":
                        Console.WriteLine(" - Gestão - Vendas Técnicas - Logística");
                        break;

                    case "Convencional":
                        Console.WriteLine(" - Administração - Controle de Qualidade - Planejamento");
                        break;
                }
            }
        }
    }
}

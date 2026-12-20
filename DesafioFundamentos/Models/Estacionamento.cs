namespace DesafioFundamentos.Models
{
    public class Estacionamento
    {
        private decimal precoInicial = 0;
        private decimal precoPorHora = 0;
        private List<string> veiculos = new List<string>();

        public Estacionamento(decimal precoInicial, decimal precoPorHora)
        {
            this.precoInicial = precoInicial;
            this.precoPorHora = precoPorHora;
        }

        public void AdicionarVeiculo()
        {
            Console.WriteLine("Digite a placa do veículo para estacionar:");

            // Pedir para o usuário digitar a placa
            string placa = (Console.ReadLine() ??"").Trim();

            //Armazena em maiúsculas
            veiculos.Add(placa.ToUpper());

            Console.WriteLine($"Veículo {placa} cadastrado com sucesso!");
        }
        public void RemoverVeiculo()
        {
            Console.WriteLine("Digite a placa do veículo para remover:");

            //Pede para o usuário digitar a placa e converte para maiúsculas
            string placa = (Console.ReadLine() ??"").Trim().ToUpper();

            // Verifica se o veículo existe
            if (veiculos.Any(x => x.ToUpper() == placa.ToUpper()))
            {
                Console.WriteLine("Digite a quantidade de horas que o veículo permaneceu estacionado:");
                int horas = 0;
                decimal valorTotal = 0;

                // Ler quantidade de horas
                horas = int.Parse(Console.ReadLine());

                // Calcular valor total
                valorTotal = precoInicial + (precoPorHora * horas);

                // Remove veículo o veículo da lista
                veiculos.Remove(placa.ToUpper());

                // Exibir resultado
                Console.WriteLine($"O Veículo {placa} foi removido e o preço total foi de: R$ {valorTotal:F2}");
            }
            else
            {
                Console.WriteLine("Desculpe, esse veículo não está estacionado aqui. Confira se digitou a placa corretamente");
            }
        }
        public void ListarVeiculos()
        {
            // Verifica se há veículos no estacionamento
            if (veiculos.Any())
            {
                Console.WriteLine("Os veículos estacionados são:");

                foreach (string veiculo  in veiculos)
                {
                    Console.WriteLine($" - {veiculo}");
                }
            }
            else
            {
                Console.WriteLine("Não há veículos estacionados.");
            }
        }
    }
}



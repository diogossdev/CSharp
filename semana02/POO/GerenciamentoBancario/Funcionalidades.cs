using System;
using System.IO;
using System.Collections.Generic;

namespace ProjetoDidi;

public class Funcionalidades
{
    //Métodos

    public static void Salvar(string nome, string senha, double saldo)
    {
        string caminhoArquivo = EntregarCaminho();

        //puxando os dados salvos
        string[] dadosSalvos = File.ReadAllLines(caminhoArquivo);

        //variável para verificar se usuário existe
        bool usuarioExiste = false;

        //verificando se o usuário já existe
        for (int i = 0; i < dadosSalvos.Length; i++)
        {
            string[] linha = dadosSalvos[i].Split(";");
            if (linha[0] == nome) //achou um nome já existente
            {
                dadosSalvos[i] = $"{nome};{senha};{saldo}";
                File.WriteAllLines(caminhoArquivo, dadosSalvos);
                usuarioExiste = true;
                break;
            }      
        }

        if (!usuarioExiste)
        {
            //salvando os dados do novo usuário
            string[] dadosUsuario = { $"{nome};{senha};{saldo}" };
            File.AppendAllLines(caminhoArquivo, dadosUsuario);
        }
    }

    public static bool VerificarNomeSenha(string nome, string senha)
    {
        string caminhoArquivo = EntregarCaminho();

        string[] dadosSalvos = File.ReadAllLines(caminhoArquivo);

        for (int i = 0; i < dadosSalvos.Length; i++)
        {
            string[] linha = dadosSalvos[i].Split(";");
            //achou um nome já existente e a senha compátivel com a do usuário
            if (linha[0] == nome && linha[1] == senha)
            {
                return true;
            }
        }
        // algum dos dois estavam errados
        return false;
    }

    public static bool VerificarNome(string nome)
    {
        string caminhoArquivo = EntregarCaminho();

        string[] dadosSalvos = File.ReadAllLines(caminhoArquivo);

        for (int i = 0; i < dadosSalvos.Length; i++)
        {
            string[] linha = dadosSalvos[i].Split(";");
            if (linha[0] == nome) //achou um nome já existente
            {
                return true;
            }
        }
        return false;
    }
    public static double VerificarSaldo(string nome)
    {
        string caminhoArquivo = EntregarCaminho();

        string[] dadosSalvos = File.ReadAllLines(caminhoArquivo);

        for (int i = 0; i < dadosSalvos.Length; i++)
        {
            string[] linha = dadosSalvos[i].Split(";");
            if (linha[0] == nome) //achou o valor do saldo
            {
                return Convert.ToDouble(linha[2]);
            }
        }
        return -1.00; //não achou o valor do saldo
    }

    private static string EntregarCaminho()
    {
        string arquivo = "desafio_banco.csv";
        string pasta = "SalvadorCSV";
        Directory.CreateDirectory(pasta);
        string caminhoArquivo = Path.Combine(pasta, arquivo);
        return caminhoArquivo;
    }

    public static void IniciarArquivo()
    {
        string caminhoArquivo = EntregarCaminho();

        string[] LinhaCSV = { "nome;senha;saldo" };

        if (!File.Exists(caminhoArquivo))
        {
            File.AppendAllLines(caminhoArquivo, LinhaCSV);
        }
    }
}
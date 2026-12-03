using BackUrbanPark.Model.DTO;
using BackUrbanPark.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BackUrbanPark.Model;

namespace BackUrbanPark.Services
{
    public static class TarifaService
    {

        public static decimal calcularPagamento(Permanencia tempoPermanencia)
        {
            decimal valorTotal = 0;
            Tarifa? tarifaVigente = TarifaRepository.BuscarVigente();

            //horas incluidas 1 - 12 // hora_adicional - 6 // Pernoite 35, diaria 50 

            if(tarifaVigente != null && tempoPermanencia !=null)


                //calculo de diárias

            {
                if (tempoPermanencia.DiasPermanencia >= 1)
                {
                    valorTotal += tarifaVigente.ValorDiaria * tempoPermanencia.DiasPermanencia;
                }


                //minutos adicionais
                if (qtd >= 1)
                {

                }

                //calculo das horas
                if (qtdHoras >= 1)
                {
                    // valor primeira hora
                    valorTotal += tarifaVigente.ValorInicial;

                    // valor horas adicionais
                    int horasAdicionais = qtdHoras - 1;
                    valorTotal += tarifaVigente.ValorHoraAdicional * horasAdicionais;
                }
                
            }
            return valorTotal;

        }
    }
}

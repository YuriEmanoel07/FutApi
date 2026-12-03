using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FutApi.Data;
using FutApi.Models;
using FutApi.Models.Enuns;
using Microsoft.AspNetCore.Mvc;

namespace FutApi.Controller
{
    [ApiController]
    [Route("[controller]")]
    public class JogadoresController : ControllerBase
    {
          private static List<Jogadores> jogadores = new List<Jogadores>()
          {
              //Jogadores aqui
              new Jogadores(){Id=1 , Nome = "Yuri Ferreirinha",Velocidade = 100, Idade = 19, classe=ClasseEnum.SaoPaulo },
              new Jogadores(){Id=2 , Nome = "Matheus Sorriso",Velocidade = 98, Idade = 20, classe=ClasseEnum.Cortinas },
              new Jogadores(){Id=3 , Nome = "Guilherme Arroganthi",Velocidade = 10, Idade = 19, classe=ClasseEnum.SaoPaulo },
          };

          private readonly DataContext _context;

          public JogadoresController(DataContext context)
        {
            _context = context;
        }

          [HttpGet("GetAll")]
             public IActionResult Get()
        {
            return Ok(jogadores);
        }

         [HttpPost]
        public async Task<IActionResult> Add(Jogadores novoJogador)
        {
            try
            {
                if (novoJogador.Velocidade > 100)
                {
                    throw new Exception("Velocidade não pode ser maior que 100");
                }
                await _context.TB_JOGADORES.AddAsync(novoJogador);
                await _context.SaveChangesAsync();
                return Ok(novoJogador.Id);
            }
            catch (System.Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut]
        public async Task<IActionResult> Update(Jogadores novoJogador)
        {
            try
            {
                if (novoJogador.Velocidade > 100)
                {
                    throw new System.Exception("Velocidade não pode ser maior que 100");
                }

                _context.TB_JOGADORES.Update(novoJogador);
                int linhasAfetadas = await _context.SaveChangesAsync();
                return Ok(linhasAfetadas);
            }
            catch (System.Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
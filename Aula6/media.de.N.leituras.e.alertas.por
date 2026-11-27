programa {
  funcao inicio() {
    inteiro I, N, acima = 0
    real temperatura, soma = 0, media 
    escreva("quantas leituras?")
    leia(N)
    para(I = 1; I <= N; I++){
      escreva("leitura" , I , ":\n")
      leia(temperatura)
      soma = soma + temperatura
      se (temperatura >26) {
        acima++
      }
    }
    
  }
}

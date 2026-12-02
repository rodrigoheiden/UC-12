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
    media = soma / N
    escreva("a media de temperatura é de ", media, ".\nEntre todas as temperaturas houveram " ,acima, " temperaturas acima de 26")
    
  }
}

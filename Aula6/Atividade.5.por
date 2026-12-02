programa {
  funcao inicio() {
    inteiro temperatura, n=0
    escreva("temperatura (0 para sair): ")
    leia (temperatura)
    enquanto (temperatura != 0) {
      se (temperatura > 26) {
        n++
      escreva ("resfriamento ligado\n")
      } senao se (temperatura < 18) {
        n++
        escreva ("aquecimento ligado\n ")
      } senao {
        n++
        escreva("temperatura confortavel\n")
      }
      escreva("temperatura (0 para sair): ")
      leia(temperatura)

    }
    escreva("sistema encerrado.\n a quantidade de leituras foi de ", n , ".")
    
  }
}
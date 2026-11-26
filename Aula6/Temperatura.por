programa {
  funcao inicio() {
    real temperatura
    escreva("temperatura (0 para sair): ")
    leia (temperatura)
    enquanto (temperatura != 0) {
      se (temperatura > 26) {
      escreva ("resfriamento ligado\n")
      } senao se (temperatura < 18) {
        escreva ("aquecimento ligado\n ")
      } senao {
        escreva("temperatura confortavel\n")
      }
      escreva("temperatura (0 para sair): ")
      leia(temperatura)

    }
    escreva("sistema encrrado.\n")
    
  }
}

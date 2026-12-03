programa {
  funcao inicio() {
    inteiro umidade
    escreva("Escreva o valor da umidade porcento ")
    leia(umidade)
    se (umidade <= 30) {
    escreva("Ar muito seco") }
    senao se(umidade >= 61) {
      escreva("Ar muito umido")
    } senao {
      escreva("umidade perfeita")
    }
  }
}

programa {
  funcao inicio() {
    cadeia sensor
    real C
    real F
    escreva("Qual é o local do sensor?")
    leia(sensor)

    escreva("Qual é a temperatura em grau Ceusius?")
    leia(C)

    F = (C*1.8) + 32
    
    escreva("A temperatura atual do ",sensor," de Graus Celsius para Fahrenheit é de" ,F, ".")
  }
}

using UnityEngine;

public static class QuizData
{
    public static Question[] questions = new Question[]
    {
        new Question()
        {
            questionText = "Какая порода кошек самая крупная?",
            answers = new string[] { "Мейн-кун", "Сиамская", "Сфинкс", "Персидская" },
            correctAnswerIndex = 0
        },
        new Question()
        {
            questionText = "Сколько часов в день спит кошка в среднем?",
            answers = new string[] { "5-7", "8-10", "12-16", "18-20" },
            correctAnswerIndex = 2
        },
        new Question()
        {
            questionText = "Какая страна считала кошек священными?",
            answers = new string[] { "Рим", "Египет", "Греция", "Китай" },
            correctAnswerIndex = 1
        },
        new Question()
        {
            questionText = "Сколько пальцев у кошки на передних лапах?",
            answers = new string[] { "4", "5", "6", "7" },
            correctAnswerIndex = 1
        },
        new Question()
        {
            questionText = "Как называется боязнь кошек?",
            answers = new string[] { "Арахнофобия", "Аилурофобия", "Акрофобия", "Клаустрофобия" },
            correctAnswerIndex = 1
        },
        new Question()
        {
            questionText = "Какая порода не имеет шерсти?",
            answers = new string[] { "Мейн-кун", "Британская", "Сфинкс", "Шотландская" },
            correctAnswerIndex = 2
        },
        new Question()
        {
            questionText = "Какой звук кошки издают при удовольствии?",
            answers = new string[] { "Шипение", "Мурчание", "Рычание", "Лай" },
            correctAnswerIndex = 1
        },
        new Question()
        {
            questionText = "Сколько лет прожила самая старая кошка?",
            answers = new string[] { "15", "20", "25", "38" },
            correctAnswerIndex = 3
        },
        new Question()
        {
            questionText = "Как кошки называются на латыни?",
            answers = new string[] { "Felis catus", "Canis lupus", "Ursus arctos", "Panthera leo" },
            correctAnswerIndex = 0
        },
        new Question()
        {
            questionText = "Какая порода известна висячими ушами?",
            answers = new string[] { "Сиамская", "Шотландская вислоухая", "Бенгальская", "Абиссинская" },
            correctAnswerIndex = 1
        }
    };
}
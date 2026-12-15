using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

public class StudyAnswer
{
    public DateTime Date;
    public int Card;
    public bool Correct;
}

partial class Kanabi
{
    private StudyAnswer[] AnswersOn(DateTime date)
    {
        return data.history.Where(entry => entry.Date.Date == date.Date).ToArray();
    }

    private void StudyCalendar(DateTime selected)
    {
        Page();
        DateTime month = new DateTime(selected.Year, selected.Month, 1);
        var monthAnswers = data.history.Where(entry => entry.Date.Year == month.Year && entry.Date.Month == month.Month);
        var counts = monthAnswers.GroupBy(entry => entry.Date.Day).ToDictionary(group => group.Key, group => group.Count());
        var header = Row();
        Btn(header, "‹ 이전 달", () => StudyCalendar(month.AddMonths(-1)), false, 100);
        header.Children.Add(T(month.ToString("yyyy년 M월"), 24));
        Btn(header, "다음 달 ›", () => StudyCalendar(month.AddMonths(1)), false, 100);
        Btn(header, "오늘", () => StudyCalendar(DateTime.Today), false, 75);
        panel.Children.Add(T("이번 달 학습 "+counts.Count+"일 · "+counts.Values.Sum()+"문제", 16));

        var weekday = Row();
        foreach (string name in new[] { "일", "월", "화", "수", "목", "금", "토" })
        {
            var label = T(name, 13);
            label.Width = 94;
            weekday.Children.Add(label);
        }
        int offset = (int)month.DayOfWeek;
        for (int week = 0; week < 6; week++)
        {
            var row = Row();
            for (int column = 0; column < 7; column++)
            {
                int day = week * 7 + column - offset + 1;
                if (day < 1 || day > DateTime.DaysInMonth(month.Year, month.Month))
                {
                    row.Children.Add(new Border { Width = 94, Height = 41 });
                    continue;
                }
                var date = month.AddDays(day - 1);
                int count;
                counts.TryGetValue(day, out count);
                string label = count == 0 ? day.ToString() : day + "  ·  " + count + "회";
                var button = Btn(row, label, () => StudyCalendar(date), date == selected || count > 0, 84, 14);
                button.Height = 33;
                button.Margin = new Thickness(5, 4, 5, 4);
                if (date == selected) button.Opacity = .78;
            }
        }
        var answers = AnswersOn(selected);
        panel.Children.Add(T(selected.ToString("M월 d일") + " · " +
            (answers.Length == 0 ? "학습 기록이 없어요" : answers.Length + "문제 · 정답 " +
                answers.Count(entry => entry.Correct) + " · 오답 " + answers.Count(entry => !entry.Correct)), 17));
        if (answers.Length == 0) return;
        var actions = Row();
        Btn(actions, "글자별 기록", () => StudyDay(selected), false, 200);
        Btn(actions, "이날 푼 글자 다시 풀기", () => ReviewDay(answers), true, 230);
    }

    private void StudyDay(DateTime date)
    {
        Page();
        var answers = AnswersOn(date);
        panel.Children.Add(T(date.ToString("M월 d일") + " 글자별 기록", 24));
        var actions = Row();
        Btn(actions, "달력으로", () => StudyCalendar(date));
        Btn(actions, "이날 푼 글자 다시 풀기", () => ReviewDay(answers), true, 230);
        var rows = new StackPanel();
        var scroll = new ScrollViewer { Height = 435, Content = rows, VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
        panel.Children.Add(scroll);
        foreach (var group in answers.GroupBy(entry => entry.Card))
        {
            int index = group.Key;
            int correct = group.Count(entry => entry.Correct);
            Btn(rows, letters[index] + "  " + Sound(index) + "    ·    정답 " + correct +
                "    ·    오답 " + (group.Count() - correct), () => Card(index, true, () => StudyDay(date)), false, 395);
        }
    }

    private void ReviewDay(StudyAnswer[] answers)
    {
        queue = new System.Collections.Generic.Queue<int>(answers.Select(entry => entry.Card).Distinct());
        total = queue.Count;
        score = 0;
        mode = 2;
        Next();
    }
}

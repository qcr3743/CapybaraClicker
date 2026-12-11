using System;
using System.Collections.Generic;
using CsvHelper;
using NUnit.Framework;

// 출석 보상표 CSV 파서가 spec-fixed.md 「CSV 형식」대로 줄을 읽는지 확인하는 테스트.
public class AttendanceRewardCsvParserTests
{
    // spec-fixed.md 「CSV 형식」의 CSV 글(CRLF, BOM 없음, 마지막 줄바꿈 없음).
    private const string SpecCsv =
        "day,type,amount\r\n" +
        "1,Gem,999\r\n" +
        "2,Gem,999\r\n" +
        "3,Gold,3000\r\n" +
        "4,Gem,4000\r\n" +
        "5,Gem,5000\r\n" +
        "6,Gem,5000\r\n" +
        "7,Gem,70000";

    [Test]
    public void spec_fixed_md_CSV_형식의_CSV_글_CRLF_마지막_줄바꿈_없음이면_7줄을_돌려준다()
    {
        // 준비: spec-fixed.md 「CSV 형식」의 CSV 글을 쓴다.
        string csv = SpecCsv;

        // 실행: 파싱한다.
        IReadOnlyList<AttendanceRewardRow> rows = AttendanceRewardCsvParser.Parse(csv);

        // 확인: 7줄이어야 한다.
        Assert.That(rows.Count, Is.EqualTo(7));
    }

    [Test]
    public void spec_fixed_md_CSV_형식의_CSV_글이면_3번째_줄은_Day_3_Type_Gold_Amount_3000이다()
    {
        // 준비: spec-fixed.md 「CSV 형식」의 CSV 글을 쓴다.
        string csv = SpecCsv;

        // 실행: 파싱해 3번째 줄을 읽는다.
        AttendanceRewardRow row = AttendanceRewardCsvParser.Parse(csv)[2];

        // 확인: day 3, Gold, 3000이어야 한다.
        Assert.That(ToText(row), Is.EqualTo("3,Gold,3000"));
    }

    [Test]
    public void 헤더가_Day_Type_Amount이면_헤더가_소문자인_같은_CSV와_7줄의_Day_Type_Amount가_모두_같다()
    {
        // 준비: 헤더만 대문자로 시작하게 바꾼 CSV를 만든다.
        string upperHeaderCsv = SpecCsv.Replace("day,type,amount", "Day,Type,Amount");

        // 실행: 두 CSV를 파싱한다.
        IReadOnlyList<AttendanceRewardRow> expected = AttendanceRewardCsvParser.Parse(SpecCsv);
        IReadOnlyList<AttendanceRewardRow> actual = AttendanceRewardCsvParser.Parse(upperHeaderCsv);

        // 확인: 7줄의 Day·Type·Amount가 모두 같아야 한다.
        Assert.That(ToTexts(actual), Is.EqualTo(ToTexts(expected)));
    }

    [Test]
    public void 헤더가_amount_day_type이고_줄이_3000_3_Gold면_칸_이름대로_읽어_Day_3_Type_Gold_Amount_3000이다()
    {
        // 준비: 칸 순서가 amount,day,type인 CSV를 만든다.
        string csv = "amount,day,type\r\n3000,3,Gold";

        // 실행: 파싱해 첫 줄을 읽는다.
        AttendanceRewardRow row = AttendanceRewardCsvParser.Parse(csv)[0];

        // 확인: 칸 이름대로 day 3, Gold, 3000이어야 한다.
        Assert.That(ToText(row), Is.EqualTo("3,Gold,3000"));
    }

    [Test]
    public void type이_gold인_줄이면_Type은_Gold다()
    {
        // 준비: type이 소문자 gold인 CSV를 만든다.
        string csv = "day,type,amount\r\n3,gold,3000";

        // 실행: 파싱해 첫 줄의 Type을 읽는다.
        CurrencyType type = AttendanceRewardCsvParser.Parse(csv)[0].Type;

        // 확인: Gold여야 한다.
        Assert.That(type, Is.EqualTo(CurrencyType.Gold));
    }

    [Test]
    public void type이_GEM인_줄이면_Type은_Gem이다()
    {
        // 준비: type이 대문자 GEM인 CSV를 만든다.
        string csv = "day,type,amount\r\n1,GEM,999";

        // 실행: 파싱해 첫 줄의 Type을 읽는다.
        CurrencyType type = AttendanceRewardCsvParser.Parse(csv)[0].Type;

        // 확인: Gem이어야 한다.
        Assert.That(type, Is.EqualTo(CurrencyType.Gem));
    }

    [Test]
    public void 값_앞뒤에_공백이_있는_줄이면_공백을_무시하고_Day_3_Type_Gold_Amount_3000으로_읽는다()
    {
        // 준비: 값 앞뒤에 공백이 있는 줄을 넣은 CSV를 만든다.
        string csv = "day,type,amount\r\n 3 , Gold , 3000 ";

        // 실행: 파싱해 첫 줄을 읽는다.
        AttendanceRewardRow row = AttendanceRewardCsvParser.Parse(csv)[0];

        // 확인: 공백을 무시하고 day 3, Gold, 3000이어야 한다.
        Assert.That(ToText(row), Is.EqualTo("3,Gold,3000"));
    }

    [Test]
    public void 줄_사이와_끝에_빈_줄이_섞인_7줄_CSV면_빈_줄을_무시하고_7줄을_돌려준다()
    {
        // 준비: 줄 사이와 끝에 빈 줄을 섞은 7줄 CSV를 만든다.
        string csv =
            "day,type,amount\r\n" +
            "1,Gem,999\r\n" +
            "\r\n" +
            "2,Gem,999\r\n" +
            "3,Gold,3000\r\n" +
            "\r\n" +
            "4,Gem,4000\r\n" +
            "5,Gem,5000\r\n" +
            "6,Gem,5000\r\n" +
            "7,Gem,70000\r\n" +
            "\r\n" +
            "\r\n";

        // 실행: 파싱한다.
        IReadOnlyList<AttendanceRewardRow> rows = AttendanceRewardCsvParser.Parse(csv);

        // 확인: 빈 줄을 빼고 7줄이어야 한다.
        Assert.That(rows.Count, Is.EqualTo(7));
    }

    [Test]
    public void 맨_앞에_BOM이_있으면_BOM이_없는_같은_CSV와_7줄의_Day_Type_Amount가_모두_같다()
    {
        // 준비: 맨 앞에 BOM을 붙인 CSV를 만든다.
        string bomCsv = "﻿" + SpecCsv;

        // 실행: 두 CSV를 파싱한다.
        IReadOnlyList<AttendanceRewardRow> expected = AttendanceRewardCsvParser.Parse(SpecCsv);
        IReadOnlyList<AttendanceRewardRow> actual = AttendanceRewardCsvParser.Parse(bomCsv);

        // 확인: 7줄의 Day·Type·Amount가 모두 같아야 한다.
        Assert.That(ToTexts(actual), Is.EqualTo(ToTexts(expected)));
    }

    [Test]
    public void 헤더에_note_칸이_더_있고_줄마다_note_값이_있으면_note를_무시하고_7줄을_돌려준다()
    {
        // 준비: note 칸이 더 있는 7줄 CSV를 만든다.
        string csv =
            "day,type,amount,note\r\n" +
            "1,Gem,999,first\r\n" +
            "2,Gem,999,second\r\n" +
            "3,Gold,3000,third\r\n" +
            "4,Gem,4000,fourth\r\n" +
            "5,Gem,5000,fifth\r\n" +
            "6,Gem,5000,sixth\r\n" +
            "7,Gem,70000,seventh";

        // 실행: 파싱한다.
        IReadOnlyList<AttendanceRewardRow> rows = AttendanceRewardCsvParser.Parse(csv);

        // 확인: 7줄이어야 한다.
        Assert.That(rows.Count, Is.EqualTo(7));
    }

    [Test]
    public void 줄바꿈이_LF이고_마지막_줄바꿈이_있는_7줄_CSV면_7줄을_돌려준다()
    {
        // 준비: 줄바꿈을 LF로 바꾸고 끝에 줄바꿈을 붙인 CSV를 만든다.
        string csv = SpecCsv.Replace("\r\n", "\n") + "\n";

        // 실행: 파싱한다.
        IReadOnlyList<AttendanceRewardRow> rows = AttendanceRewardCsvParser.Parse(csv);

        // 확인: 7줄이어야 한다.
        Assert.That(rows.Count, Is.EqualTo(7));
    }

    [Test]
    public void 헤더만_있는_CSV면_빈_목록을_돌려준다()
    {
        // 준비: 헤더만 있는 CSV를 만든다.
        string csv = "day,type,amount";

        // 실행: 파싱한다.
        IReadOnlyList<AttendanceRewardRow> rows = AttendanceRewardCsvParser.Parse(csv);

        // 확인: 빈 목록이어야 한다.
        Assert.That(rows, Is.Empty);
    }

    [Test]
    public void csv가_null이면_ArgumentNullException을_던진다()
    {
        // 준비와 실행: null을 파싱한다.
        TestDelegate parse = () => AttendanceRewardCsvParser.Parse(null);

        // 확인: ArgumentNullException이 나야 한다.
        Assert.Throws<ArgumentNullException>(parse);
    }


    [Test]
    public void 헤더가_day_type이라_amount_칸이_없으면_KeyNotFoundException을_던진다()
    {
        // 준비와 실행: 헤더에서 amount 칸만 뺀 CSV를 파싱한다.
        string csv = SpecCsv.Replace("day,type,amount", "day,type");
        TestDelegate parse = () => AttendanceRewardCsvParser.Parse(csv);

        // 확인: KeyNotFoundException이 나야 한다.
        Assert.Throws<KeyNotFoundException>(parse);
    }

    [Test]
    public void Parse는_4번째_줄이_4_Gem처럼_칸이_모자라면_CsvFormatException을_던진다()
    {
        // 준비와 실행: 4번째 줄을 4,Gem으로 바꾼 CSV를 파싱한다.
        string csv = SpecCsv.Replace("4,Gem,4000", "4,Gem");
        TestDelegate parse = () => AttendanceRewardCsvParser.Parse(csv);

        // 확인: CsvFormatException이 나야 한다.
        Assert.Throws<CsvFormatException>(parse);
    }

    [Test]
    public void Parse는_3번째_줄의_amount가_abc면_CsvFormatException을_던진다()
    {
        // 준비와 실행: 3번째 줄의 amount를 abc로 바꾼 CSV를 파싱한다.
        string csv = SpecCsv.Replace("3,Gold,3000", "3,Gold,abc");
        TestDelegate parse = () => AttendanceRewardCsvParser.Parse(csv);

        // 확인: CsvFormatException이 나야 한다.
        Assert.Throws<CsvFormatException>(parse);
    }

    [Test]
    public void Parse는_3번째_줄의_amount가_빈_값이면_CsvFormatException을_던진다()
    {
        // 준비와 실행: 3번째 줄의 amount를 빈 값(3,Gold,)으로 바꾼 CSV를 파싱한다.
        string csv = SpecCsv.Replace("3,Gold,3000", "3,Gold,");
        TestDelegate parse = () => AttendanceRewardCsvParser.Parse(csv);

        // 확인: CsvFormatException이 나야 한다.
        Assert.Throws<CsvFormatException>(parse);
    }

    [Test]
    public void Parse는_3번째_줄의_day가_x면_CsvFormatException을_던진다()
    {
        // 준비와 실행: 3번째 줄의 day를 x로 바꾼 CSV를 파싱한다.
        string csv = SpecCsv.Replace("3,Gold,3000", "x,Gold,3000");
        TestDelegate parse = () => AttendanceRewardCsvParser.Parse(csv);

        // 확인: CsvFormatException이 나야 한다.
        Assert.Throws<CsvFormatException>(parse);
    }

    [Test]
    public void Parse는_3번째_줄의_type이_1이면_CsvFormatException을_던진다()
    {
        // 준비와 실행: 3번째 줄의 type을 1로 바꾼 CSV를 파싱한다.
        string csv = SpecCsv.Replace("3,Gold,3000", "3,1,3000");
        TestDelegate parse = () => AttendanceRewardCsvParser.Parse(csv);

        // 확인: CsvFormatException이 나야 한다.
        Assert.Throws<CsvFormatException>(parse);
    }

    [Test]
    public void Parse는_3번째_줄의_type이_Diamond면_CsvFormatException을_던진다()
    {
        // 준비와 실행: 3번째 줄의 type을 Diamond로 바꾼 CSV를 파싱한다.
        string csv = SpecCsv.Replace("3,Gold,3000", "3,Diamond,3000");
        TestDelegate parse = () => AttendanceRewardCsvParser.Parse(csv);

        // 확인: CsvFormatException이 나야 한다.
        Assert.Throws<CsvFormatException>(parse);
    }

    [Test]
    public void Parse는_3번째_줄의_type이_0이면_CsvFormatException을_던진다()
    {
        // 준비와 실행: 3번째 줄의 type을 0으로 바꾼 CSV를 파싱한다.
        string csv = SpecCsv.Replace("3,Gold,3000", "3,0,3000");
        TestDelegate parse = () => AttendanceRewardCsvParser.Parse(csv);

        // 확인: CsvFormatException이 나야 한다.
        Assert.Throws<CsvFormatException>(parse);
    }

    // 줄 하나를 "day,type,amount" 글로 바꾼다. 세 값을 한 번에 비교하기 위해 쓴다.
    private static string ToText(AttendanceRewardRow row)
    {
        return $"{row.Day},{row.Type},{row.Amount.ToString(System.Globalization.CultureInfo.InvariantCulture)}";
    }

    // 줄 목록을 "day,type,amount" 글 목록으로 바꾼다.
    private static List<string> ToTexts(IReadOnlyList<AttendanceRewardRow> rows)
    {
        var texts = new List<string>();
        foreach (AttendanceRewardRow row in rows)
        {
            texts.Add(ToText(row));
        }
        return texts;
    }
}

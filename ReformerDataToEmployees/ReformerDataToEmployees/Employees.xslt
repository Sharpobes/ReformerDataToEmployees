<?xml version="1.0" encoding="UTF-8"?>
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform">

  <xsl:output method="xml" indent="yes" encoding="utf-8"/>

  <!--
    Muenchian grouping key: группируем <item> по уникальной комбинации name+surname.
    Работает для обоих форматов: Data1.xml (плоские item) и Data2.xml (item вложены в month-элементы).
    XPath //item выбирает все item вне зависимости от уровня вложенности.
  -->
  <xsl:key name="by-employee" match="item" use="concat(@name, '|', @surname)"/>

  <xsl:template match="/">
    <Employees>
      <!--
        Выбираем «первые представители» каждой группы: из всех item берём только те,
        чей generate-id совпадает с generate-id первого элемента своей группы.
        Это и есть классическая техника Muenchian grouping.
      -->
      <xsl:apply-templates
        select="//item[generate-id() = generate-id(key('by-employee', concat(@name, '|', @surname))[1])]">
        <xsl:sort select="@surname"/>
        <xsl:sort select="@name"/>
      </xsl:apply-templates>
    </Employees>
  </xsl:template>

  <!--
    Для каждого «первого представителя» группы создаём элемент Employee
    и выводим все salary-записи этой группы.
    Атрибут total намеренно не считается здесь, так как значения amount содержат
    запятую ("3001,10") — это невалидное число для XPath 1.0 number().
    Атрибут total добавляется после преобразования в C# (согласно заданию).
  -->
  <xsl:template match="item">
    <xsl:variable name="key" select="concat(@name, '|', @surname)"/>
    <Employee name="{@name}" surname="{@surname}">
      <xsl:for-each select="key('by-employee', $key)">
        <salary amount="{@amount}" mount="{@mount}"/>
      </xsl:for-each>
    </Employee>
  </xsl:template>

</xsl:stylesheet>

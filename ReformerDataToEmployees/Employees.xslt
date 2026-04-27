<?xml version="1.0" encoding="UTF-8"?>
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform">

  <xsl:output method="xml" indent="yes" encoding="utf-8"/>

  <!--
    Muenchian grouping key: группировка по связке name|surname.
    Работает для обоих форматов: Data1.xml (плоский) и Data2.xml (nested по месяцам),
    т.к. //item выбирает <item> на любой глубине дерева.
  -->
  <xsl:key name="emp-key" match="item" use="concat(@name, '|', @surname)"/>

  <xsl:template match="/">
    <Employees>
      <!--
        Выбираем первый item для каждой уникальной пары name|surname.
        generate-id() гарантирует, что мы возьмём ровно одного представителя группы.
      -->
      <xsl:apply-templates
        select="//item[generate-id() = generate-id(key('emp-key', concat(@name, '|', @surname))[1])]">
        <xsl:sort select="@surname"/>
        <xsl:sort select="@name"/>
      </xsl:apply-templates>
    </Employees>
  </xsl:template>

  <xsl:template match="item">
    <Employee name="{@name}" surname="{@surname}">
      <!-- Все выплаты данного сотрудника, отсортированные по месяцу -->
      <xsl:for-each select="key('emp-key', concat(@name, '|', @surname))">
        <xsl:sort select="@mount"/>
        <salary amount="{@amount}" mount="{@mount}"/>
      </xsl:for-each>
    </Employee>
  </xsl:template>

</xsl:stylesheet>

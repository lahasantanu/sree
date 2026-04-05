<?xml version="1.0" encoding="utf-8"?>
<xsl:stylesheet version="1.0"
  xmlns:xsl="http://www.w3.org/1999/XSL/Transform"
  xmlns:wix="http://schemas.microsoft.com/wix/2006/wi"
  exclude-result-prefixes="wix">

  <!-- Drop __pycache__ -->
  <xsl:template match="wix:File[contains(@Source, '__pycache__')]" />

  <!-- Drop .pyc -->
  <xsl:template match="wix:File[contains(@Source, '.pyc')]" />

  <!-- Drop dist-info RECORD / WHEEL -->
  <xsl:template match="wix:File[contains(@Source, '.dist-info') and
    (contains(@Source,'RECORD') or contains(@Source,'WHEEL'))]" />

  <!-- Identity transform -->
  <xsl:template match="@*|node()">
    <xsl:copy>
      <xsl:apply-templates select="@*|node()" />
    </xsl:copy>
  </xsl:template>

</xsl:stylesheet>
